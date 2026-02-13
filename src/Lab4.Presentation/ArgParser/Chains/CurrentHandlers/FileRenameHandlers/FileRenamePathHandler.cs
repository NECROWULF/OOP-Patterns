using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileRenameDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileRenameHandlers;

public class FileRenamePathHandler : FileRenameArgsHandler
{
    public override ChainResolveResult Apply(IEnumerator<string> iterator, FileRenameBuilder builder)
    {
        builder.WithPath(iterator.Current);
        return base.Apply(iterator, builder);
    }
}
