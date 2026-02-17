using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeListDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.TreeListHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers.TreeHandlers;

public class TreeListHandler : Handler
{
    private const string ExpectedString = "list";

    private readonly ITreeListArgsHandler _handler;

    public TreeListHandler(ITreeListArgsHandler handler)
    {
        _handler = handler;
    }

    protected override bool CheckString(IEnumerator<string> iterator)
    {
        return iterator.Current == ExpectedString;
    }

    protected override ChainResolveResult GetResult(IEnumerator<string> iterator)
    {
        if (iterator.MoveNext() is false)
        {
            return new ChainResolveResult.Failure("args expected");
        }

        var builder = new TreeListBuilder();

        return _handler.Apply(iterator, builder);
    }
}
