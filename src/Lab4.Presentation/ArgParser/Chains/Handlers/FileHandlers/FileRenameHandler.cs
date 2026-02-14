using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileRenameDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileRenameHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers.FileHandlers;

public class FileRenameHandler : Handler
{
    private const string ExpectedString = "rename";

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

        var builder = new FileRenameBuilder();

        IFileRenameArgsHandler handler = new FileRenamePathHandler()
            .AddNext(new FileRenameNameHandler())
            .AddNext(new FileRenameTerminationHandler());

        return handler.Apply(iterator, builder);
    }
}
