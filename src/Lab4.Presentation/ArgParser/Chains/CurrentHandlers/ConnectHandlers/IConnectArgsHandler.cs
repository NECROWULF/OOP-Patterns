using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.ConnectHandlers;

public interface IConnectArgsHandler
{
    ChainResolveResult Apply(IEnumerator<string> iterator, ConnectBuilder builder);

    IConnectArgsHandler AddNext(IConnectArgsHandler handler);
}
