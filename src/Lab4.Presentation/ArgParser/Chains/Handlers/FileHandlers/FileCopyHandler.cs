using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCopyDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileCopyHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers.FileHandlers;

public class FileCopyHandler : Handler
{
    private const string ExpectedString = "copy";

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

        var builder = new FileCopyBuilder();

        IFileCopyArgsHandler handler = new FileCopySoursePathHandler()
            .AddNext(new FileCopyDestinationPathHandler())
            .AddNext(new FileCopyTerminationHandler());

        return handler.Apply(iterator, builder);
    }
}
