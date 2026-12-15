#region Purpose
// PascalCase file fixture; the console's .editorconfig excludes it from TW0001 through excluded_files.
#endregion

namespace TimeWarp.SourceGenerators.TestConsole;

public class PascalCaseTest
{
    public string GetPascalMessage()
    {
        return "This message is from a PascalCase source file!";
    }
}
