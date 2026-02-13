using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.ConnectHandlers.Flags;

public interface IConnectFlagHandler
{
    IConnectFlagHandler AddNext(IConnectFlagHandler handler);

    FlagParsingResult ParseFlag(IEnumerator<string> iterator, ConnectBuilder builder);
}
