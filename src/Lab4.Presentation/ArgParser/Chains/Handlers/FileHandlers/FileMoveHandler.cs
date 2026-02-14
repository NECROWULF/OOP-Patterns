using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileMoveDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileMoveHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers.FileHandlers;

public class FileMoveHandler : Handler
{
    private const string ExpectedString = "move";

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

        var builder = new FileMoveBuilder();

        IFileMoveArgsHandler handler = new FileMoveSoursePathHandler()
            .AddNext(new FileMoveDestinationPathHandler())
            .AddNext(new FileMoveTerminationHandler());

        return handler.Apply(iterator, builder);
    }
}
