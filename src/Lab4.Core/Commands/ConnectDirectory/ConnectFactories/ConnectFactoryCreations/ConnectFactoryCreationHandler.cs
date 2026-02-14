namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory.ConnectFactories.ConnectFactoryCreations;

public abstract class ConnectFactoryCreationHandler : IConnectFactoryCreationHandler
{
    private IConnectFactoryCreationHandler? _next = null;

    public IConnectFactory? Apply(string name)
    {
        if (CheckString(name))
        {
            return CreateFactory();
        }
        else
        {
            return _next?.Apply(name) ?? null;
        }
    }

    public IConnectFactoryCreationHandler AddNext(IConnectFactoryCreationHandler handler)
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

    protected abstract bool CheckString(string arg);

    protected abstract IConnectFactory? CreateFactory();
}
