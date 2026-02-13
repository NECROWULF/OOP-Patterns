using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileMoveDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileMoveHandlers;

public class FileMoveSoursePathHandler : FileMoveArgsHandler
{
    public override ChainResolveResult Apply(IEnumerator<string> iterator, FileMoveBuilder builder)
    {
        builder.WithSourcePath(iterator.Current);
        return base.Apply(iterator, builder);
    }
}
