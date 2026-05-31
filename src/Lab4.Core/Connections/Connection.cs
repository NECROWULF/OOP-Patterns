using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;

public class Connection
{
    public IFileSystem? FileSystem { get; private set; } = null;

    public void Connect(IFileSystem fileSystem)
    {
        FileSystem = fileSystem;
    }

    public void Disconnect()
    {
        FileSystem = null;
    }

    public bool IsDisconnected()
    {
        return FileSystem == null;
    }
}
