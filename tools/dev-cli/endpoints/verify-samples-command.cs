#region Purpose
// Verifies that the code samples under samples/ build
#endregion
#region Design
// The org dev-CLI standard requires a verify-samples route (ganda repo audit
// dev-cli-capabilities), so the route stays. Task 055-007 replaced the old stub,
// which printed "Samples verified successfully!" without checking anything,
// with output that names what was observed:
// - no samples/ directory or no project in it: says there is nothing to verify, exit 0
// - otherwise builds each samples/**/*.csproj in Release; any failed build exits non-zero
// It never reports a sample as verified unless that sample's build succeeded
#endregion

namespace DevCli.Commands;

[NuruRoute("verify-samples", Description = "Build every project under samples/; reports when there is nothing to verify")]
internal sealed class VerifySamplesCommand : ICommand<Unit>
{
  internal sealed class Handler : IRequestHandler<VerifySamplesCommand, Unit>
  {
    private readonly ITerminal Terminal;

    public Handler(ITerminal terminal)
    {
      Terminal = terminal;
    }

    public async ValueTask<Unit> Handle(VerifySamplesCommand command, CancellationToken ct)
    {
      string? repoRoot = Git.FindRoot();
      if (repoRoot is null)
      {
        Terminal.WriteErrorLine("Error: could not find repository root.");
        Environment.ExitCode = 1;
        return Unit.Value;
      }

      string samplesDirectory = Path.Combine(repoRoot, "samples");
      string[] projects = Directory.Exists(samplesDirectory)
        ? Directory.GetFiles(samplesDirectory, "*.csproj", SearchOption.AllDirectories)
        : [];

      if (projects.Length == 0)
      {
        Terminal.WriteLine("No sample projects under samples/; nothing to verify.");
        return Unit.Value;
      }

      Array.Sort(projects, StringComparer.Ordinal);
      foreach (string project in projects)
      {
        string relativePath = Path.GetRelativePath(repoRoot, project);
        Terminal.WriteLine($"Building sample {relativePath} (Release)...");
        int exitCode = await DotNet.Build(project)
          .WithConfiguration("Release")
          .WithWorkingDirectory(repoRoot)
          .WithNoValidation()
          .Build()
          .RunAsync(ct);

        if (exitCode != 0)
        {
          Terminal.WriteErrorLine($"Sample build failed: {relativePath}".Red());
          Environment.ExitCode = exitCode;
          return Unit.Value;
        }
      }

      Terminal.WriteLine($"Verified {projects.Length} sample project(s): all built.".Green());
      return Unit.Value;
    }
  }
}
