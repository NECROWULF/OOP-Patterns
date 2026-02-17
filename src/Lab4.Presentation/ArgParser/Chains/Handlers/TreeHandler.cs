namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers;

public class TreeHandler : Handler
{
    private const string ExpectedString = "tree";

    private readonly IHandler _handler;

    public TreeHandler(IHandler handler)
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
            return new ChainResolveResult.Failure("expected 2nd part of command");
        }

        return _handler.Apply(iterator);
    }
}
