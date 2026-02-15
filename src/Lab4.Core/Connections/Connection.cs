using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.ConnectionStates;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;

public class Connection
{
    public IConnectionState? ConnectionState { get; set; }

    public bool Connect(IConnectionState? newState)
    {
        if (newState == null)
        {
            return false;
        }
        else
        {
            ConnectionState = newState;
            return true;
        }
    }

    public void Disconnect()
    {
        ConnectionState = null;
    }

    public string? GetAbsoluteFilePath(string path, bool checkExistanse = true)
    {
        if (ConnectionState?.ConnectionPath == null
            || ConnectionState?.CurrentPath == null)
        {
            return null;
        }

        if (checkExistanse is false || File.Exists(Path.Combine(
                ConnectionState.ConnectionPath,
                ConnectionState.CurrentPath,
                path)))
        {
            return Path.Combine(ConnectionState.ConnectionPath, ConnectionState.CurrentPath, path);
        }
        else if (File.Exists(Path.Combine(ConnectionState.ConnectionPath, path)))
        {
            return Path.Combine(ConnectionState.ConnectionPath, path);
        }
        else
        {
            return null;
        }
    }

    public string? GetAbsoluteDirectoryPath(string path)
    {
        if (ConnectionState?.ConnectionPath == null
            || ConnectionState?.CurrentPath == null)
        {
            return null;
        }

        if (Directory.Exists(Path.Combine(
                ConnectionState.ConnectionPath,
                ConnectionState.CurrentPath,
                path)))
        {
            return Path.Combine(ConnectionState.ConnectionPath, ConnectionState.CurrentPath, path);
        }
        else if (Directory.Exists(Path.Combine(ConnectionState.ConnectionPath, path)))
        {
            return Path.Combine(ConnectionState.ConnectionPath, path);
        }
        else
        {
            return null;
        }
    }

    public bool IsDisconnected()
    {
        return ConnectionState == null;
    }
}
