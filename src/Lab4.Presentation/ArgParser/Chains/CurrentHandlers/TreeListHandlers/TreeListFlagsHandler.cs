using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeListDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.TreeListHandlers.Flags;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.TreeListHandlers;

public class TreeListFlagsHandler : TreeListArgsHandler
{
    private ITreeListFlagHandler? _flags = null;

    public override ChainResolveResult Apply(IEnumerator<string> iterator, TreeListBuilder builder)
    {
        if (_flags == null)
        {
            throw new NullReferenceException("Flag doesn't exist");
        }

        do
        {
            FlagParsingResult flagParsingResult = _flags.ParseFlag(iterator, builder);
            if (flagParsingResult is FlagParsingResult.Failure failure)
            {
                return new ChainResolveResult.Failure(failure.Message);
            }
        }
        while (iterator.MoveNext());

        return Build(builder);
    }

    public ITreeListArgsHandler AddFlag(ITreeListFlagHandler flag)
    {
        if (_flags == null)
        {
            _flags = flag;
        }
        else
        {
            _flags.AddNext(flag);
        }

        return this;
    }
}
