using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileMoveDirectory;
using Path = Itmo.ObjectOrientedProgramming.Lab4.Core.Path;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileMoveHandlers;

public class FileMoveDestinationPathHandler : FileMoveArgsHandler
{
    public override ChainResolveResult Apply(IEnumerator<string> iterator, FileMoveBuilder builder)
    {
        builder.WithDestinationPath(new Path(iterator.Current));
        return base.Apply(iterator, builder);
    }
}
