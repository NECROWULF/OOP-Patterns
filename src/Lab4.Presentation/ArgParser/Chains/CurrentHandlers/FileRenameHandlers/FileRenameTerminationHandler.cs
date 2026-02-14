using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileRenameDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileRenameHandlers;

public class FileRenameTerminationHandler : IFileRenameArgsHandler
{
    private IFileRenameArgsHandler? _next = null;

    public ChainResolveResult Apply(IEnumerator<string> iterator, FileRenameBuilder builder)
    {
        return new ChainResolveResult.Failure("expected no args");
    }

    public IFileRenameArgsHandler AddNext(IFileRenameArgsHandler handler)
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
