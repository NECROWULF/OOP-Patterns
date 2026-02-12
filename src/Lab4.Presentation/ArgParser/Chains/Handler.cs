namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains;

public abstract class Handler : IHandler
{
    private IHandler? _next = null;

    public IHandler AddNext(IHandler handler)
    {
        if (_next == null)
        {
            _next = handler;
        }
        else
        {
            _next.AddNext(handler);
        }

        return this;
    }

    public ChainResolveResult Apply(IEnumerator<string> iterator)
    {
        if (CheckString(iterator))
        {
            return GetResult(iterator);
        }
        else
        {
            return CallNext(iterator);
        }
    }

    protected abstract bool CheckString(IEnumerator<string> iterator);

    protected abstract ChainResolveResult GetResult(IEnumerator<string> iterator);

    private ChainResolveResult CallNext(IEnumerator<string> iterator)
    {
        return _next?.Apply(iterator)
               ?? new ChainResolveResult.Failure("handler not found");
    }
}
