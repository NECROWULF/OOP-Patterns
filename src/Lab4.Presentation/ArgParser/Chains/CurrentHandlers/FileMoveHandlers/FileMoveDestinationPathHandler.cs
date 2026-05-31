using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileMoveDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileMoveHandlers;

public class FileMoveDestinationPathHandler : FileMoveArgsHandler
{
    public override ChainResolveResult Apply(IEnumerator<string> iterator, FileMoveBuilder builder)
    {
        builder.WithDestinationPath(iterator.Current);
        return base.Apply(iterator, builder);
    }
}
