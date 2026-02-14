using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeGotoDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.TreeGotoHandlers;

public class TreeGotoTerminationHandler : ITreeGotoArgsHandler
{
    private ITreeGotoArgsHandler? _next = null;

    public ChainResolveResult Apply(IEnumerator<string> iterator, TreeGotoBuilder builder)
    {
        return new ChainResolveResult.Failure("expected no args");
    }

    public ITreeGotoArgsHandler AddNext(ITreeGotoArgsHandler handler)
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
