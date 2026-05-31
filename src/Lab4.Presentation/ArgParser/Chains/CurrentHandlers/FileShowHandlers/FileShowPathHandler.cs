using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileShowHandlers;

public class FileShowPathHandler : FileShowArgsHandler
{
    public override ChainResolveResult Apply(IEnumerator<string> iterator, FileShowBuilder builder)
    {
        builder.WithPath(iterator.Current);
        return base.Apply(iterator, builder);
    }
}
