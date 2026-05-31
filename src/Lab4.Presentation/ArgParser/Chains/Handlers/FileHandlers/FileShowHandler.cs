using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileShowHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers.FileHandlers;

public class FileShowHandler : Handler
{
    private const string ExpectedString = "show";

    private readonly IFileShowArgsHandler _handler;

    public FileShowHandler(IFileShowArgsHandler handler)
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

        var builder = new FileShowBuilder();

        return _handler.Apply(iterator, builder);
    }
}
