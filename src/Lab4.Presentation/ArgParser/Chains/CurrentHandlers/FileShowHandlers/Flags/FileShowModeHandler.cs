using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory.FileShowFactories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory.FileShowFactories.FileShowFactoryCreations;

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

        var handler = new ConsoleFileShowFactoryCreationHandler();
        IFileShowFactory? factory = handler.Apply(iterator.Current);
        if (factory is not null)
        {
            builder.WithMode(factory);
            return new FlagParsingResult.Success();
        }

        return new FlagParsingResult.Failure("Flag value is invalid");
    }
}
