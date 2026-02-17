using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.ConnectHandlers.FileSystemFactoryHandlers;

public class LocalFileSystemFactoryHandler : FileSystemFactoryHandler
{
    public LocalFileSystemFactoryHandler(string expectedString) : base(expectedString)
    {
    }

    protected override IFileSystemFactory CreateFactory()
    {
        return new LocalFileSystemFactory();
    }
}
