using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileRenameDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileRenameHandlers;

public class FileRenameNameHandler : FileRenameArgsHandler
{
    public override ChainResolveResult Apply(IEnumerator<string> iterator, FileRenameBuilder builder)
    {
        builder.WithName(iterator.Current);
        return base.Apply(iterator, builder);
    }
}
