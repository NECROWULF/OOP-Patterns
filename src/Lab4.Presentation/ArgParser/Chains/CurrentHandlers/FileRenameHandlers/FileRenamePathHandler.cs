using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileRenameDirectory;
using Path = Itmo.ObjectOrientedProgramming.Lab4.Core.Path;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileRenameHandlers;

public class FileRenamePathHandler : FileRenameArgsHandler
{
    public override ChainResolveResult Apply(IEnumerator<string> iterator, FileRenameBuilder builder)
    {
        builder.WithPath(new Path(iterator.Current));
        return base.Apply(iterator, builder);
    }
}
