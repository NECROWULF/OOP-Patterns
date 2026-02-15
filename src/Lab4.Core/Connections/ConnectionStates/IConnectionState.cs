using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileCopiers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileDeleters;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileMovers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileRenamers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileShowers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.ConnectionStates;

public interface IConnectionState
{
    string ConnectionPath { get; }

    string CurrentPath { get; set; }

    IFileCopier FileCopier { get; }

    IFileRenamer FileRenamer { get; }

    IFileDeleter FileDeleter { get; }

    IFileMover FileMover { get; }

    IFileShower FileShower { get; }
}
