using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeListDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.TreeListHandlers.Flags;

public interface ITreeListFlagHandler
{
    ITreeListFlagHandler AddNext(ITreeListFlagHandler handler);

    FlagParsingResult ParseFlag(IEnumerator<string> iterator, TreeListBuilder builder);
}
