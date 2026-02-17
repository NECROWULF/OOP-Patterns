using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.FileSystems.Visitors;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileCopiers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileDeleters;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileMovers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileRenamers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileShowers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.FileSystems;

public class LocalFileSystem : IFileSystem
{
    private string? GetAbsoluteFilePath(string path, bool checkExistanse = true)
    {
        if (checkExistanse is false || File.Exists(Path.Combine(
                ConnectionPath,
                CurrentPath,
                path)))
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

    private string? GetAbsoluteDirectoryPath(string path, bool checkExistanse = true)
    {
        if (checkExistanse is false || File.Exists(Path.Combine(
                ConnectionPath,
                CurrentPath,
                path)))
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

    public LocalFileSystem(string connectionPath)
    {
        ConnectionPath = connectionPath;
        CurrentPath = ".";
    }

    public string ConnectionPath { get; init; }

    public string CurrentPath { get; set; }

    private readonly LocalFileCopier _fileCopier = new LocalFileCopier();

    private readonly LocalFileRenamer _fileRenamer = new LocalFileRenamer();

    private readonly LocalFileDeleter _fileDeleter = new LocalFileDeleter();

    private readonly LocalFileMover _fileMover = new LocalFileMover();

    private readonly LocalFileShower _fileShower = new LocalFileShower();

    public ResolveResult MoveFile(string source, string destination)
    {
        string? absoluteSource = GetAbsoluteFilePath(source);
        if (absoluteSource == null) return new ResolveResult.Failure("file not found" + source);
        string? absoluteDestination = GetAbsoluteFilePath(destination);
        if (absoluteDestination == null) return new ResolveResult.Failure("file not found" + destination);
        return _fileMover.MoveFile(absoluteSource, absoluteDestination);
    }

    public ResolveResult CopyFile(string source, string destination)
    {
        string? absoluteSource = GetAbsoluteFilePath(source);
        if (absoluteSource == null) return new ResolveResult.Failure("file not found");
        string? absoluteDestination = GetAbsoluteFilePath(destination);
        if (absoluteDestination == null) return new ResolveResult.Failure("file not found");
        return _fileCopier.CopyFile(absoluteSource, absoluteDestination);
    }

    public ResolveResult DeleteFile(string path)
    {
        string? absolutePath = GetAbsoluteFilePath(path);
        if (absolutePath == null) return new ResolveResult.Failure("file not found");
        return _fileDeleter.DeleteFile(absolutePath);
    }

    public ResolveResult ShowFile(string path, TextWriter writer)
    {
        string? absolutePath = GetAbsoluteFilePath(path);
        if (absolutePath == null) return new ResolveResult.Failure("file not found");
        return _fileShower.ShowFile(absolutePath, writer);
    }

    public ResolveResult RenameFile(string path, string name)
    {
        string? absolutePath = GetAbsoluteFilePath(path);
        if (absolutePath == null) return new ResolveResult.Failure("file not found");
        return _fileRenamer.RenameFile(absolutePath, name);
    }

    public ResolveResult SetCurrentPath(string path)
    {
        string oldPath = CurrentPath;

        string? absolutePath = GetAbsoluteDirectoryPath(path);
        if (absolutePath == null)
        {
            return new ResolveResult.Failure("file not found");
        }

        CurrentPath = path;

        if (Path.GetRelativePath(ConnectionPath, path).StartsWith(".."))
        {
            CurrentPath = oldPath;
            return new ResolveResult.Failure("file not found");
        }

        return new ResolveResult.Success();
    }

    public void Tree(int depth)
    {
        TreeListVisitor visitor = new TreeListVisitorBuilder()
            .WithDepth(depth)
            .Build();
        visitor.Visit(new DirectoryFileSystemComponent(Path.Combine(ConnectionPath, CurrentPath)));
    }
}
