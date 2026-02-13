using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeGotoDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.TreeGotoHandlers;

public interface ITreeGotoArgsHandler
{
    ChainResolveResult Apply(IEnumerator<string> iterator, TreeGotoBuilder builder);

    ITreeGotoArgsHandler AddNext(ITreeGotoArgsHandler handler);
}
