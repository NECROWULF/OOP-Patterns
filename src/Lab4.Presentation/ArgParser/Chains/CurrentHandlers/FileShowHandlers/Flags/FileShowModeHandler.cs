using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileShowHandlers.Flags;

public class FileShowModeHandler : FileShowFlagHandler
{
    protected override bool CheckString(IEnumerator<string> iterator)
    {
        return iterator.Current == "-m";
    }

    protected override FlagParsingResult Resolve(IEnumerator<string> iterator, FileShowBuilder builder)
    {
        if (iterator.MoveNext() is false)
        {
            return new FlagParsingResult.Failure("Flag value is missing");
        }

        if (Enum.TryParse<FileShowMode>(iterator.Current, true, out FileShowMode mode))
        {
            builder.WithMode(mode);
            return new FlagParsingResult.Success();
        }

        return new FlagParsingResult.Failure("Flag value is invalid");
    }
}
