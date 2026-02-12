using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileDeleteDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileDeleteHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers.FileHandlers;

public class FileDeleteHandler : Handler
{
    private const string ExpectedString = "delete";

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

        var builder = new FileDeleteBuilder();

        var handler = new FileDeletePathHandler();

        return handler.Apply(iterator, builder);
    }
}
