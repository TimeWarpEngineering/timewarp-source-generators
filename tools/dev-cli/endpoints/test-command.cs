#region Purpose
// Run the test suite
#endregion
#region Design
// Builds and runs each console in TestProjects.RelativePaths in Release: the
// generator test-console, the analyzer and code-fix tests console, and the
// dev-cli tests console (CI mode, release outcome and probe checks; task 055-007)
// Fails on non-zero exit from build or run
// Streams output via Amuru RunAsync by default; --quiet uses CaptureAsync
// --coverage restores the local dotnet-coverage tool and wraps each console run
// Each covered run writes one Cobertura file under artifacts/coverage
// The tool targets net8.0. DOTNET_ROLL_FORWARD=Major lets it start on the 11.0.x SDK
// A plain test run does not collect. The workflow test step sets Coverage
#endregion

namespace DevCli.Commands;

[NuruRoute("test", Description = "Run the test suite")]
internal sealed class TestCommand : ICommand<Unit>
{
  [Option("quiet", "q", Description = "Hide test output unless the command fails")]
  public bool Quiet { get; set; }

  [Option("coverage", "c", Description = "Collect Cobertura code coverage into artifacts/coverage")]
  public bool Coverage { get; set; }

  internal sealed class Handler : IRequestHandler<TestCommand, Unit>
  {
    private readonly ITerminal Terminal;
    private readonly CommandRunner Runner;

    public Handler(ITerminal terminal)
    {
      Terminal = terminal;
      Runner = new(terminal);
    }

    public async ValueTask<Unit> Handle(TestCommand command, CancellationToken ct)
    {
      string? repoRoot = Runner.FindRoot();
      if (repoRoot is null) return Unit.Value;

      Terminal.WriteLine("Running test suite...");
      foreach (string path in TestProjects.RelativePaths)
      {
        if (!await BuildOneAsync(repoRoot, path, command.Quiet, ct)) return Unit.Value;
      }

      if (command.Coverage && !await RestoreCoverageToolAsync(repoRoot, command.Quiet, ct)) return Unit.Value;

      foreach (string path in TestProjects.RelativePaths)
      {
        if (!await RunOneAsync(repoRoot, path, command, ct)) return Unit.Value;
      }

      Terminal.WriteLine("\nTests completed successfully!".Green());
      return Unit.Value;
    }

    private async Task<bool> BuildOneAsync(string repoRoot, string relativePath, bool quiet, CancellationToken ct)
    {
      string testProjectPath = Path.Combine(repoRoot, relativePath);
      Terminal.WriteLine($"Building {relativePath} (Release)...");
      CommandResult command = DotNet.Build(testProjectPath)
        .WithConfiguration("Release")
        .WithWorkingDirectory(repoRoot)
        .WithNoValidation()
        .Build();

      return await Runner.RunAsync(command, quiet, "Test project build failed!", ct);
    }

    private async Task<bool> RestoreCoverageToolAsync(string repoRoot, bool quiet, CancellationToken ct)
    {
      Terminal.WriteLine("Restoring local dotnet-coverage tool...");
      CommandResult restore = DotNet.Tool()
        .WithWorkingDirectory(repoRoot)
        .Restore()
        .WithNoValidation()
        .Build();

      return await Runner.RunAsync(restore, quiet, "dotnet tool restore failed; cannot collect coverage", ct);
    }

    private async Task<bool> RunOneAsync(string repoRoot, string relativePath, TestCommand options, CancellationToken ct)
    {
      string testProjectPath = Path.Combine(repoRoot, relativePath);
      Terminal.WriteLine($"Running {relativePath} (Release)...");
      if (!options.Coverage)
      {
        CommandResult command = DotNet.Run()
          .WithProject(testProjectPath)
          .WithConfiguration("Release")
          .WithNoBuild()
          .WithWorkingDirectory(repoRoot)
          .WithNoValidation()
          .Build();

        return await Runner.RunAsync(command, options.Quiet, "Tests failed!", ct);
      }

      string coverageDirectory = Path.Combine(repoRoot, "artifacts", "coverage");
      Directory.CreateDirectory(coverageDirectory);
      string outputPath = Path.Combine(
        coverageDirectory,
        Path.GetFileNameWithoutExtension(relativePath) + ".cobertura.xml");

      // dotnet-coverage 18.12.0 targets net8.0. Major roll-forward starts it on the 11.0.x SDK.
      CommandResult covered = DotNet.Tool()
        .WithWorkingDirectory(repoRoot)
        .WithEnvironmentVariable("DOTNET_ROLL_FORWARD", "Major")
        .Run("dotnet-coverage")
        .WithArguments
        (
          "collect",
          "--nologo",
          "--output-format", "cobertura",
          "--output", outputPath,
          "--",
          "dotnet", "run",
          "--project", testProjectPath,
          "--configuration", "Release",
          "--no-build"
        )
        .WithNoValidation()
        .Build();

      if (!await Runner.RunAsync(covered, options.Quiet, "Tests failed!", ct))
      {
        return false;
      }

      if (File.Exists(outputPath))
      {
        return true;
      }

      Terminal.WriteErrorLine($"Coverage file was not written: {outputPath}".Red());
      Environment.ExitCode = 1;
      return false;
    }
  }
}
