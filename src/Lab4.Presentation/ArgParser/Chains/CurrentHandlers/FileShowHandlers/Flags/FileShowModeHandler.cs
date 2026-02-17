using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileShowHandlers.TextWriterHandler;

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

        var handler = new ConsoleTextWriterHandler("console");
        TextWriter? writer = handler.Apply(iterator.Current);
        if (writer is not null)
        {
            builder.WithMode(writer);
            return new FlagParsingResult.Success();
        }

        return new FlagParsingResult.Failure("Flag value is invalid");
    }
}
