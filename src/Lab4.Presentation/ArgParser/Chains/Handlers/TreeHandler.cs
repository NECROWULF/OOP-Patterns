using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers.TreeHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers;

public class TreeHandler : Handler
{
    private const string ExpectedString = "tree";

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

        IHandler chain = new TreeGotoHandler()
            .AddNext(new TreeListHandler());
        return chain.Apply(iterator);
    }
}
