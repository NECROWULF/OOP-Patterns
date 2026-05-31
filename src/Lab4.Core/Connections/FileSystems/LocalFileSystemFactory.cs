namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.FileSystems;

public record LocalFileSystemFactory : IFileSystemFactory
{
    public IFileSystem Create(string connectionPath)
    {
        return new LocalFileSystem(connectionPath);
    }
}
