using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.ConnectHandlers.FileSystemFactoryHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.ConnectHandlers.Flags;

public class ConnectModeHandler : ConnectFlagHandler
{
    protected override bool CheckString(IEnumerator<string> iterator)
    {
        return iterator.Current == "-m";
    }

    protected override FlagParsingResult Resolve(IEnumerator<string> iterator, ConnectBuilder builder)
    {
        if (iterator.MoveNext() is false)
        {
            return new FlagParsingResult.Failure("Flag value is missing");
        }

        var handler = new LocalFileSystemFactoryHandler("local");

        IFileSystemFactory? factory = handler.Apply(iterator.Current);
        if (factory is not null)
        {
            builder.WithMode(factory);
            return new FlagParsingResult.Success();
        }

        return new FlagParsingResult.Failure("Flag value is invalid");
    }
}
