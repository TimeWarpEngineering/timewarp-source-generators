#region Purpose
// Executes the full CI/CD pipeline with mode detection
#endregion
#region Design
// Auto-detects mode from GITHUB_EVENT_NAME or accepts explicit --mode flag.
// The mode comes from the shared CiModeDetector (TimeWarp.Nuru.DevCli):
// push -> merge, release -> release, workflow_dispatch -> merge, pull_request
// and unset -> pr. An unknown --mode throws there; this handler prints it and
// exits 1 before any step runs. Task 055-007 (RR-pipeline-04).
//   pr/merge: classify -> clean -> build -> test
// Classify is the shared PullRequestBuildClassifier (TimeWarp.Nuru.DevCli).
// On a pull request that changes only non-build paths (kanban, documentation,
// ...) it prints its message and the run exits 0. Every other event builds.
// workflow.yml has no paths filter on pull_request, so every pull request
// reports CI. For the packed readme, package logo and workflow scripts, see
// pullRequestBuild.buildPaths in .tools/timewarp/dev-cli/dev.jsonc. Tasks 043 and 063.
//   release:  API key -> tag match -> NuGet lookup -> clean -> build -> test -> push
// The release API key comes only from the environment (ReleaseApiKey:
// NUGET_API_KEY_OIDC, then NUGET_API_KEY_SECRET). workflow.yml sets both on
// release events. There is no --api-key option, so the key is never a
// dev workflow argument, and only its source is printed.
// The shared check-version gate stops on an inconclusive lookup. NuGetPushClassifier
// reports a skipped duplicate separately from a newly published package.
// Invokes sibling command handlers in-process so CI needs no self-install
// The test step sets Coverage so CI writes Cobertura under artifacts/coverage
// Clean uses IRepoCleanService (no shell to ./bin/dev)
// Release version comes from Version in source/Directory.Build.props and
// must match the git tag (GITHUB_REF_NAME) on release events
// Pack is GeneratePackageOnBuild; push targets artifacts/packages/*.nupkg
// Handlers return ValueTask because Mediator 15 removed ICommandHandler.
#endregion

namespace DevCli.Commands;

[NuruRoute("workflow", Description = "Execute full CI/CD pipeline")]
internal sealed class WorkflowCommand : ICommand<Unit>
{
  [Option("mode", "m", Description = "CI mode: pr, merge, or release; any other value fails (auto-detected from GITHUB_EVENT_NAME if not specified). Release reads the NuGet key from NUGET_API_KEY_OIDC or NUGET_API_KEY_SECRET")]
  public string? Mode { get; set; }

  internal sealed class Handler : IRequestHandler<WorkflowCommand, Unit>
  {
    private const string PackageId = "TimeWarp.SourceGenerators";
    private const string NuGetSource = "https://api.nuget.org/v3/index.json";

    private readonly ITerminal Terminal;
    private readonly IRepoCleanService RepoCleanService;
    private readonly CheckVersionCommand.Handler CheckVersion;

    public Handler
    (
      ITerminal terminal,
      IRepoCleanService repoCleanService,
      NuGetVersionService nuGetVersionService,
      IRepoConfigService repoConfigService,
      IPackableProjectService packableProjectService
    )
    {
      Terminal = terminal;
      RepoCleanService = repoCleanService;
      CheckVersion = new(terminal, nuGetVersionService, repoConfigService, packableProjectService);
    }

    public async ValueTask<Unit> Handle(WorkflowCommand command, CancellationToken ct)
    {
      string? repoRoot = new CommandRunner(Terminal).FindRoot();
      if (repoRoot is null) return Unit.Value;

      if (!TryDetermineMode(command.Mode, out CiMode mode)) return Unit.Value;
      Terminal.WriteLine($"Starting CI workflow (mode: {mode})...");

      if (mode == CiMode.Release)
      {
        await RunReleaseWorkflowAsync(repoRoot, ct);
      }
      else
      {
        await RunPrWorkflowAsync(repoRoot, ct);
      }

      if (Environment.ExitCode == 0)
        Terminal.WriteLine("\nWorkflow completed successfully!".Green());

      return Unit.Value;
    }

    private bool TryDetermineMode(string? explicitMode, out CiMode mode)
    {
      string? eventName = Environment.GetEnvironmentVariable("GITHUB_EVENT_NAME");
      try
      {
        mode = CiModeDetector.DetermineMode(explicitMode, eventName);
      }
      catch (ArgumentException exception)
      {
        Terminal.WriteErrorLine($"Error: {exception.Message}".Red());
        Environment.ExitCode = 1;
        mode = default;
        return false;
      }

      Terminal.WriteLine
      (
        string.IsNullOrEmpty(explicitMode)
          ? $"Detected GITHUB_EVENT_NAME: {eventName ?? "(not set)"} -> Mode: {mode}"
          : $"Explicit --mode {explicitMode} -> Mode: {mode}"
      );
      return true;
    }

    private async Task RunPrWorkflowAsync(string repoRoot, CancellationToken ct)
    {
      PullRequestBuildDecision decision = await PullRequestBuildClassifier.DecideAsync(repoRoot, ct);
      Terminal.WriteLine(decision.Message);
      if (!decision.RequiresBuild) return;

      if (!await RunStepAsync("Clean", () => CleanAsync(ct))) return;
      if (!await RunStepAsync("Build", () => new BuildCommand.Handler(Terminal).Handle(new BuildCommand(), ct))) return;
      await RunStepAsync("Test", () => RunTestsAsync(ct));
    }

    private async Task RunReleaseWorkflowAsync(string repoRoot, CancellationToken ct)
    {
      ReleaseApiKey apiKey = SelectApiKey();
      if (apiKey.Source == ReleaseApiKeySource.None) return;

      string? version = PropsVersionReader.Read(repoRoot);
      if (version is null)
      {
        Terminal.WriteErrorLine("Error: could not read Version from source/Directory.Build.props.".Red());
        Environment.ExitCode = 1;
        return;
      }

      if (Environment.GetEnvironmentVariable("GITHUB_EVENT_NAME") == "release")
      {
        TagAssertionResult tag = TagAssertion.Validate(Environment.GetEnvironmentVariable("GITHUB_REF_NAME"), version);
        if (!tag.IsValid)
        {
          Terminal.WriteErrorLine($"Error: {tag.Error}".Red());
          Environment.ExitCode = 1;
          return;
        }

        Terminal.WriteLine($"Release tag '{tag.ExpectedTag}' matches Version '{version}'.");
      }

      CheckVersionCommand check = new() { Package = PackageId, SourceVersion = version };
      if (!await RunStepAsync("Check NuGet", () => CheckVersion.Handle(check, ct))) return;
      if (!await RunStepAsync("Clean", () => CleanAsync(ct))) return;
      if (!await RunStepAsync("Build", () => new BuildCommand.Handler(Terminal).Handle(new BuildCommand(), ct))) return;
      if (!await RunStepAsync("Test", () => RunTestsAsync(ct))) return;
      await PushPackageAsync(repoRoot, version, apiKey, ct);
    }

    private async ValueTask<Unit> CleanAsync(CancellationToken ct)
    {
      Terminal.WriteLine("Cleaning repository artifacts...");
      CleanResult result = await RepoCleanService.CleanAsync(ct);
      Terminal.WriteLine
      (
        $"Clean complete: {result.ObjDirectoriesDeleted} obj, {result.BinDirectoriesDeleted} bin, {result.RootBinFilesCleaned} root-bin items."
      );
      return Unit.Value;
    }

    private ValueTask<Unit> RunTestsAsync(CancellationToken ct) =>
      new TestCommand.Handler(Terminal).Handle(new TestCommand { Coverage = true }, ct);

    private async Task<bool> RunStepAsync(string title, Func<ValueTask<Unit>> step)
    {
      Terminal.WriteLine($"\n=== {title} ===");
      await step();

      if (Environment.ExitCode != 0)
      {
        Terminal.WriteErrorLine($"{title} failed!".Red());
        return false;
      }
      return true;
    }

    private ReleaseApiKey SelectApiKey()
    {
      ReleaseApiKey apiKey = ReleaseApiKey.FromEnvironment();
      switch (apiKey.Source)
      {
        case ReleaseApiKeySource.Oidc:
          Terminal.WriteLine("Using the NuGet API key from OIDC Trusted Publishing.");
          break;
        case ReleaseApiKeySource.Secret:
          Terminal.WriteLine("OIDC Trusted Publishing unavailable; using the org NuGet API key secret.");
          break;
        default:
          Terminal.WriteErrorLine
          (
            $"::error::No NuGet API key: {ReleaseApiKey.OidcVariable} and {ReleaseApiKey.SecretVariable} are both empty.".Red()
          );
          Environment.ExitCode = 1;
          break;
      }

      return apiKey;
    }

    private async Task PushPackageAsync(string repoRoot, string version, ReleaseApiKey apiKey, CancellationToken ct)
    {
      Terminal.WriteLine("\n=== Push to NuGet ===");

      string nupkgPath = Path.Combine(repoRoot, "artifacts", "packages", $"{PackageId}.{version}.nupkg");
      if (!File.Exists(nupkgPath))
      {
        Terminal.WriteErrorLine($"Error: package not found: {nupkgPath}".Red());
        Environment.ExitCode = 1;
        return;
      }

      Terminal.WriteLine($"Pushing {PackageId}.{version}.nupkg...");

      DotNetNuGetPushBuilder push = DotNet.NuGet()
        .WithWorkingDirectory(repoRoot)
        .Push(nupkgPath)
        .WithSource(NuGetSource)
        .WithSkipDuplicate()
        .WithNoValidation()
        .WithApiKey(apiKey.Value!);

      // Captured so the outcome can be read. NuGet does not echo the API key.
      CommandOutput output = await push.CaptureAsync(ct);
      Terminal.WriteLine(output.Combined);

      switch (NuGetPushClassifier.Classify(output.ExitCode, output.Combined))
      {
        case NuGetPushOutcome.Failed:
          Terminal.WriteErrorLine("Push failed!".Red());
          Environment.ExitCode = output.ExitCode;
          return;
        case NuGetPushOutcome.Duplicate:
          Terminal.WriteLine
          (
            $"\n{PackageId} {version} already exists on NuGet.org; the push skipped it. No new version was published.".Yellow()
          );
          return;
        case NuGetPushOutcome.Unconfirmed:
          Terminal.WriteLine
          (
            $"\nPush exited 0 but NuGet did not confirm a new package. Check NuGet.org for {PackageId} {version}.".Yellow()
          );
          return;
        default:
          Terminal.WriteLine($"\nPublished {PackageId} {version} to NuGet.org!".Green());
          return;
      }
    }
  }
}
