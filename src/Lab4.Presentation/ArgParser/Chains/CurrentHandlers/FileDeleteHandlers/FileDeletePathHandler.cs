using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileDeleteDirectory;
using Path = Itmo.ObjectOrientedProgramming.Lab4.Core.Path;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileDeleteHandlers;

public class FileDeletePathHandler : FileDeleteArgsHandler
{
    public override ChainResolveResult Apply(IEnumerator<string> iterator, FileDeleteBuilder builder)
    {
        builder.WithPath(new Path(iterator.Current));
        return base.Apply(iterator, builder);
    }
}
