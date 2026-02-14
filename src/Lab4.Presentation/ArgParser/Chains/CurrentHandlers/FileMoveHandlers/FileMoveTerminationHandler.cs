using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileMoveDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileMoveHandlers;

public class FileMoveTerminationHandler : IFileMoveArgsHandler
{
    private IFileMoveArgsHandler? _next = null;

    public ChainResolveResult Apply(IEnumerator<string> iterator, FileMoveBuilder builder)
    {
        return new ChainResolveResult.Failure("expected no args");
    }

    public IFileMoveArgsHandler AddNext(IFileMoveArgsHandler handler)
    {
        if (_next is null)
        {
            _next = handler;
        }
        else
        {
            _next.AddNext(handler);
        }

        return this;
    }
}
