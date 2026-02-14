using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCopyDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileCopyHandlers;

public class FileCopyTerminationHandler : IFileCopyArgsHandler
{
    private IFileCopyArgsHandler? _next = null;

    public ChainResolveResult Apply(IEnumerator<string> iterator, FileCopyBuilder builder)
    {
        return new ChainResolveResult.Failure("expected no args");
    }

    public IFileCopyArgsHandler AddNext(IFileCopyArgsHandler handler)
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
