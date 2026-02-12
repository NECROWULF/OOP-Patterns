using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileShowHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileShowHandlers.Flags;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers.FileHandlers;

public class FileShowHandler : Handler
{
    private const string ExpectedString = "show";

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

        IFileShowArgsHandler handler = new FileShowPathHandler()
            .AddNext(
                new FileShowFlagsHandler()
                    .AddFlag(new FileShowModeHandler()));

        return handler.Apply(iterator, builder);
    }
}
