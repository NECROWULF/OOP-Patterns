namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory.FileShowFactories.FileShowFactoryCreations;

public abstract class FileShowFactoryCreationHandler : IFileShowFactoryCreationHandler
{
    private IFileShowFactoryCreationHandler? _next = null;

    public IFileShowFactory? Apply(string name)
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

    public IFileShowFactoryCreationHandler AddNext(IFileShowFactoryCreationHandler handler)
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

    protected abstract IFileShowFactory? CreateFactory();
}
