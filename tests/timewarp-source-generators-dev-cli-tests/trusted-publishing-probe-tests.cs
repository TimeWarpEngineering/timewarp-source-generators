#region Purpose
// Runs the trusted-publishing probe script with simulated login outcomes, and checks
// that workflow.yml keeps the probe separate from the release fallback.
#endregion
#region Design
// The script runs under pwsh with a literal outcome string; nothing logs in.
// The workflow checks read workflow.yml as text: only a release may continue past
// a failed login, the probe step runs after a failed login and passes the login
// outcome, and no API key reaches the dev workflow command line. Task 055-007.
#endregion

namespace TimeWarp.SourceGenerators.DevCliTests;

internal static class TrustedPublishingProbeTests
{
  private const string OkLine = "Trusted publishing OK";

  public static IEnumerable<(string Name, Func<Task> Body)> Cases =>
  [
    ("probe succeeds only on a successful login", LoginSuccess_Should_PrintOkAndExitZero),
    ("probe fails on a failed login", () => LoginNotSuccess_Should_FailWithoutOk("failure")),
    ("probe fails on a cancelled login", () => LoginNotSuccess_Should_FailWithoutOk("cancelled")),
    ("probe fails on a skipped login", () => LoginNotSuccess_Should_FailWithoutOk("skipped")),
    ("probe fails on an empty outcome", () => LoginNotSuccess_Should_FailWithoutOk("")),
    ("only a release continues past a failed login", Sync(Workflow_Should_LimitContinueOnErrorToRelease)),
    ("probe step reads the login outcome after a failure", Sync(Workflow_Should_RunProbeScriptWithLoginOutcome)),
    ("release key reaches dev workflow only through the environment", Sync(Workflow_Should_HandOffKeyThroughEnvironment))
  ];

  private static async Task LoginSuccess_Should_PrintOkAndExitZero()
  {
    CommandOutput output = await RunProbeAsync("success");
    Check.Equal(0, output.ExitCode, "probe exit code on success");
    Check.Contains(OkLine, output.Combined, "probe output on success");
  }

  private static async Task LoginNotSuccess_Should_FailWithoutOk(string outcome)
  {
    CommandOutput output = await RunProbeAsync(outcome);
    Check.Equal(1, output.ExitCode, $"probe exit code on '{outcome}'");
    Check.DoesNotContain(OkLine, output.Combined, $"probe output on '{outcome}'");
    Check.Contains("::error::Trusted publishing probe failed", output.Combined, $"probe output on '{outcome}'");
  }

  private static void Workflow_Should_LimitContinueOnErrorToRelease()
  {
    string workflow = ReadWorkflow();
    Check.Contains("continue-on-error: ${{ github.event_name == 'release' }}", workflow, "login step continue-on-error");
    Check.DoesNotContain("continue-on-error: true", workflow, "workflow.yml");
  }

  private static void Workflow_Should_RunProbeScriptWithLoginOutcome()
  {
    string workflow = ReadWorkflow();
    Check.Contains("if: ${{ !cancelled() && github.event_name == 'workflow_dispatch' && inputs.mode == 'probe' }}", workflow, "probe step condition");
    Check.Contains("LOGIN_OUTCOME: ${{ steps.nuget-login.outcome }}", workflow, "probe step env");
    Check.Contains("./.github/scripts/trusted-publishing-probe.ps1 -LoginOutcome $env:LOGIN_OUTCOME", workflow, "probe step run");
  }

  private static void Workflow_Should_HandOffKeyThroughEnvironment()
  {
    string workflow = ReadWorkflow();
    Check.DoesNotContain("--api-key", workflow, "workflow.yml");
    Check.Contains("run: dotnet run --file tools/dev-cli/dev.cs -- workflow\n", workflow, "CI pipeline run line");
    Check.Contains($"{ReleaseApiKey.OidcVariable}: ${{{{ github.event_name == 'release' &&", workflow, "OIDC key env");
    Check.Contains($"{ReleaseApiKey.SecretVariable}: ${{{{ github.event_name == 'release' &&", workflow, "secret key env");
  }

  private static string ReadWorkflow() =>
    File.ReadAllText(RepoPaths.Combine(".github", "workflows", "workflow.yml")).ReplaceLineEndings("\n");

  private static Task<CommandOutput> RunProbeAsync(string outcome) =>
    Shell.Builder("pwsh")
      .WithArguments
      (
        "-NoProfile",
        "-NonInteractive",
        "-File", RepoPaths.Combine(".github", "scripts", "trusted-publishing-probe.ps1"),
        "-LoginOutcome", outcome
      )
      .WithNoValidation()
      .CaptureAsync();

  private static Func<Task> Sync(Action action) => () =>
  {
    action();
    return Task.CompletedTask;
  };
}
