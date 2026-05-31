using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeListDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.TreeListHandlers.Flags;

public abstract class TreeListFlagHandler : ITreeListFlagHandler
{
    private ITreeListFlagHandler? _next = null;

    public ITreeListFlagHandler AddNext(ITreeListFlagHandler handler)
    {
        if (_next == null)
        {
            _next = handler;
        }
        else
        {
            _next.AddNext(handler);
        }

        return this;
    }

    public FlagParsingResult ParseFlag(IEnumerator<string> iterator, TreeListBuilder builder)
    {
        if (CheckString(iterator))
        {
            return Resolve(iterator, builder);
        }

        if (_next == null)
        {
            return new FlagParsingResult.Failure("Flag doesn't exist");
        }

        return _next.ParseFlag(iterator, builder);
    }

    protected abstract bool CheckString(IEnumerator<string> iterator);

    protected abstract FlagParsingResult Resolve(IEnumerator<string> iterator, TreeListBuilder builder);
}
