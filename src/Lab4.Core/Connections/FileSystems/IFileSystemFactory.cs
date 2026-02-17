namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.FileSystems;

public interface IFileSystemFactory
{
    IFileSystem Create(string connectionPath);
}
