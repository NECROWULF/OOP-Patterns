using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileDeleteDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileDeleteHandlers;

public class FileDeleteTerminationHandler : IFileDeleteArgsHandler
{
    private IFileDeleteArgsHandler? _next = null;

    public ChainResolveResult Apply(IEnumerator<string> iterator, FileDeleteBuilder builder)
    {
        return new ChainResolveResult.Failure("expected no args");
    }

    public IFileDeleteArgsHandler AddNext(IFileDeleteArgsHandler handler)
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
