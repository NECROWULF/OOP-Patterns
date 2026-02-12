using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCopyDirectory;
using Path = Itmo.ObjectOrientedProgramming.Lab4.Core.Path;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileCopyHandlers;

public class FileCopySoursePathHandler : FileCopyArgsHandler
{
    public override ChainResolveResult Apply(IEnumerator<string> iterator, FileCopyBuilder builder)
    {
        builder.WithSourcePath(new Path(iterator.Current));
        return base.Apply(iterator, builder);
    }
}
