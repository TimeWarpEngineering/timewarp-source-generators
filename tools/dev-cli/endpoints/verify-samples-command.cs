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
      CommandRunner runner = new(Terminal);
      string? repoRoot = runner.FindRoot();
      if (repoRoot is null) return Unit.Value;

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
        CommandResult build = DotNet.Build(project)
          .WithConfiguration("Release")
          .WithWorkingDirectory(repoRoot)
          .WithNoValidation()
          .Build();

        if (!await runner.RunAsync(build, false, $"Sample build failed: {relativePath}", ct))
        {
          return Unit.Value;
        }
      }

      Terminal.WriteLine($"Verified {projects.Length} sample project(s): all built.".Green());
      return Unit.Value;
    }
  }
}
