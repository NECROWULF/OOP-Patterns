using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCopyDirectory;
using Path = Itmo.ObjectOrientedProgramming.Lab4.Core.Path;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileCopyHandlers;

public class FileCopyDestinationPathHandler : FileCopyArgsHandler
{
    public override ChainResolveResult Apply(IEnumerator<string> iterator, FileCopyBuilder builder)
    {
        builder.WithDestinationPath(new Path(iterator.Current));
        return base.Apply(iterator, builder);
    }
}
