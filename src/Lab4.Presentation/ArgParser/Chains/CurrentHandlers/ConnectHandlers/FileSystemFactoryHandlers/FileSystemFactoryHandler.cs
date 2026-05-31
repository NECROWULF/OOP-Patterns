using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.ConnectHandlers.
    FileSystemFactoryHandlers;

public abstract class FileSystemFactoryHandler : IFileSystemFactoryHandler
{
    private readonly string _expectedString;

    private IFileSystemFactoryHandler? _next = null;

    protected FileSystemFactoryHandler(string expectedString)
    {
        _expectedString = expectedString;
    }

    public IFileSystemFactory? Apply(string name)
    {
        if (name == _expectedString)
        {
            return CreateFactory();
        }
        else
        {
            return _next?.Apply(name) ?? null;
        }
    }

    public IFileSystemFactoryHandler AddNext(IFileSystemFactoryHandler handler)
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

    protected abstract IFileSystemFactory CreateFactory();
}
