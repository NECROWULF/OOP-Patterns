using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.ConnectHandlers.FileSystemFactoryHandlers;

public interface IFileSystemFactoryHandler
{
    IFileSystemFactory? Apply(string name);

    IFileSystemFactoryHandler AddNext(IFileSystemFactoryHandler handler);
}
