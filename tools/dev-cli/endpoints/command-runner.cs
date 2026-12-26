#region Purpose
// Report missing repository roots and command failures consistently across local handlers.
#endregion

namespace DevCli.Commands;

internal sealed class CommandRunner(ITerminal terminal)
{
  internal string? FindRoot()
  {
    string? root = Git.FindRoot();
    if (root is null)
    {
      terminal.WriteErrorLine("Error: could not find repository root.");
      Environment.ExitCode = 1;
    }

    return root;
  }

  internal async Task<bool> RunAsync(CommandResult command, bool quiet, string message, CancellationToken ct)
  {
    if (quiet)
    {
      CommandOutput result = await command.CaptureAsync(ct);
      if (!result.Success)
      {
        terminal.WriteErrorLine(result.Combined);
        terminal.WriteErrorLine(message.Red());
        Environment.ExitCode = 1;
        return false;
      }

      return true;
    }

    int exitCode = await command.RunAsync(ct);
    if (exitCode != 0)
    {
      terminal.WriteErrorLine(message.Red());
      Environment.ExitCode = exitCode;
      return false;
    }

    return true;
  }
}
