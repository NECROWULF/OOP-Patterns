using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory;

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

        if (Enum.TryParse<ConnectMode>(iterator.Current, true, out ConnectMode mode))
        {
            builder.WithMode(mode);
            return new FlagParsingResult.Success();
        }

        return new FlagParsingResult.Failure("Flag value is invalid");
    }
}
