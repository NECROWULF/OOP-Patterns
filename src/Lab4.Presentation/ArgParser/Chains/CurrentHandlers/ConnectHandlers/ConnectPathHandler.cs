using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory;
using Path = Itmo.ObjectOrientedProgramming.Lab4.Core.Path;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.ConnectHandlers;

public class ConnectPathHandler : ConnectArgsHandler
{
    public override ChainResolveResult Apply(IEnumerator<string> iterator, ConnectBuilder builder)
    {
        builder.WithPath(new Path(iterator.Current));
        return base.Apply(iterator, builder);
    }
}
