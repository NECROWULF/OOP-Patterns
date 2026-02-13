using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeListDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.TreeListHandlers;

public interface ITreeListArgsHandler
{
    ChainResolveResult Apply(IEnumerator<string> iterator, TreeListBuilder builder);

    ITreeListArgsHandler AddNext(ITreeListArgsHandler handler);
}
