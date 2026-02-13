using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.ConnectHandlers;

public class ConnectPathHandler : ConnectArgsHandler
{
    public override ChainResolveResult Apply(IEnumerator<string> iterator, ConnectBuilder builder)
    {
        builder.WithPath(iterator.Current);
        return base.Apply(iterator, builder);
    }
}
