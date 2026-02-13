using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCopyDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileCopyHandlers;

public class FileCopySoursePathHandler : FileCopyArgsHandler
{
    public override ChainResolveResult Apply(IEnumerator<string> iterator, FileCopyBuilder builder)
    {
        builder.WithSourcePath(iterator.Current);
        return base.Apply(iterator, builder);
    }
}
