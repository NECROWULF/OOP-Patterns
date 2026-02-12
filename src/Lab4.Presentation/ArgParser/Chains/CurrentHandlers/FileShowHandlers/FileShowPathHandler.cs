using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory;
using Path = Itmo.ObjectOrientedProgramming.Lab4.Core.Path;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileShowHandlers;

public class FileShowPathHandler : FileShowArgsHandler
{
    public override ChainResolveResult Apply(IEnumerator<string> iterator, FileShowBuilder builder)
    {
        builder.WithPath(new Path(iterator.Current));
        return base.Apply(iterator, builder);
    }
}
