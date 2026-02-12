using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers.FileHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers;

public class FileHandler : Handler
{
    private const string ExpectedString = "file";

    protected override bool CheckString(IEnumerator<string> iterator)
    {
        return iterator.Current == ExpectedString;
    }

    protected override ChainResolveResult GetResult(IEnumerator<string> iterator)
    {
        if (iterator.MoveNext() is false)
        {
            return new ChainResolveResult.Failure("Expected second part of command");
        }

        IHandler chain = new FileDeleteHandler()
            .AddNext(new FileCopyHandler())
            .AddNext(new FileMoveHandler())
            .AddNext(new FileShowHandler())
            .AddNext(new FileRenameHandler());

        return chain.Apply(iterator);
    }
}
