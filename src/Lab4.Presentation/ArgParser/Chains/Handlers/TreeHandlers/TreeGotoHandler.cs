using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeGotoDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.TreeGotoHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers.TreeHandlers;

public class TreeGotoHandler : Handler
{
    private const string ExpectedString = "goto";

    private readonly ITreeGotoArgsHandler _handler;

    public TreeGotoHandler(ITreeGotoArgsHandler handler)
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

        var builder = new TreeGotoBuilder();

        return _handler.Apply(iterator, builder);
    }
}
