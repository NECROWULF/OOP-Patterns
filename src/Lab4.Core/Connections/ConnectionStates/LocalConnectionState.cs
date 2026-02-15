using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileCopiers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileDeleters;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileMovers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileRenamers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileShowers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.ConnectionStates;

public class LocalConnectionState : IConnectionState
{
    private LocalConnectionState(string connectionPath)
    {
        ConnectionPath = connectionPath;
        CurrentPath = connectionPath;
    }

    public string ConnectionPath { get; }

    public string CurrentPath { get; set; }

    public IFileCopier FileCopier { get; } = new LocalFileCopier();

    public IFileRenamer FileRenamer { get; } = new LocalFileRenamer();

    public IFileDeleter FileDeleter { get; } = new LocalFileDeleter();

    public IFileMover FileMover { get; } = new LocalFileMover();

    public IFileShower FileShower { get; } = new LocalFileShower();

    public static LocalConnectionState? Create(string connectionPath)
    {
        if (Directory.Exists(connectionPath))
        {
            return new LocalConnectionState(connectionPath);
        }

        return null;
    }
}
