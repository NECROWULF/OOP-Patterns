using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.ConnectHandlers;

public abstract class ConnectArgsHandler : IConnectArgsHandler
{
    private IConnectArgsHandler? _next = null;

    public virtual ChainResolveResult Apply(IEnumerator<string> iterator, ConnectBuilder builder)
    {
        return CallNext(iterator, builder);
    }

    public IConnectArgsHandler AddNext(IConnectArgsHandler handler)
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

    protected virtual ChainResolveResult CallNext(
        IEnumerator<string> iterator,
        ConnectBuilder builder)
    {
        if (_next is not null && iterator.MoveNext())
        {
            return _next.Apply(iterator, builder);
        }

        return Build(builder);
    }

    protected ChainResolveResult Build(ConnectBuilder builder)
    {
        CommandBuildResult buildResult = builder.Build();
        if (buildResult is CommandBuildResult.Success success)
        {
            return new ChainResolveResult.Success(success.Command);
        }

        return new ChainResolveResult.Failure("cannot build command");
    }
}
