using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeGotoDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.TreeGotoHandlers;

public class TreeGotoPathHandler : TreeGotoArgsHandler
{
    public override ChainResolveResult Apply(IEnumerator<string> iterator, TreeGotoBuilder builder)
    {
        builder.WithPath(iterator.Current);
        return base.Apply(iterator, builder);
    }
}
