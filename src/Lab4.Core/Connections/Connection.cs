using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileCopiers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileDeleters;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileMovers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileRenamers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileShowers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;

public class Connection
{
    public string? ConnectionPath { get; private set; } = null;

    public string? CurrentPath { get; set; } = null;

    public IFileCopier? FileCopier { get; private set; } = null;

    public IFileRenamer? FileRenamer { get; private set; } = null;

    public IFileDeleter? FileDeleter { get; private set; } = null;

    public IFileMover? FileMover { get; private set; } = null;

    public IFileShower? FileShower { get; private set; } = null;

    public bool LocalConnect(string connectionPath)
    {
        if (Directory.Exists(connectionPath) is false)
        {
            return false;
        }
        else
        {
            ConnectionPath = connectionPath;
            CurrentPath = ".";
            FileRenamer = new LocalFileRenamer();
            FileCopier = new LocalFileCopier();
            FileShower = new LocalFileShower();
            FileDeleter = new LocalFileDeleter();
            FileMover = new LocalFileMover();
        }

        return true;
    }

    public void Disconnect()
    {
        ConnectionPath = null;
        CurrentPath = null;
        FileRenamer = null;
        FileCopier = null;
        FileShower = null;
        FileDeleter = null;
        FileMover = null;
    }

    public string? GetAbsoluteFilePath(string path, bool checkExistanse = true)
    {
        if (ConnectionPath == null
            || CurrentPath == null)
        {
            return null;
        }

        if (checkExistanse is false || File.Exists(Path.Combine(ConnectionPath, CurrentPath, path)))
        {
            return Path.Combine(ConnectionPath, CurrentPath, path);
        }
        else if (File.Exists(Path.Combine(ConnectionPath, path)))
        {
            return Path.Combine(ConnectionPath, path);
        }
        else
        {
            return null;
        }
    }

    public string? GetAbsoluteDirectoryPath(string path)
    {
        if (ConnectionPath == null
            || CurrentPath == null)
        {
            return null;
        }

        if (Directory.Exists(Path.Combine(ConnectionPath, CurrentPath, path)))
        {
            return Path.Combine(ConnectionPath, CurrentPath, path);
        }
        else if (Directory.Exists(Path.Combine(ConnectionPath, path)))
        {
            return Path.Combine(ConnectionPath, path);
        }
        else
        {
            return null;
        }
    }

    public bool IsDisconnected()
    {
        return ConnectionPath == null || CurrentPath == null;
    }
}
