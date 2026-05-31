using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileDeleteDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileDeleteHandlers;

public class FileDeletePathHandler : FileDeleteArgsHandler
{
    public override ChainResolveResult Apply(IEnumerator<string> iterator, FileDeleteBuilder builder)
    {
        builder.WithPath(iterator.Current);
        return base.Apply(iterator, builder);
    }
}
