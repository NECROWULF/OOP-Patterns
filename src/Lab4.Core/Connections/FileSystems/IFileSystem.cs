using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.FileSystems;

public interface IFileSystem
{
    ResolveResult MoveFile(string source, string destination);

    ResolveResult CopyFile(string source, string destination);

    ResolveResult DeleteFile(string path);

    ResolveResult ShowFile(string path, TextWriter writer);

    ResolveResult RenameFile(string path, string name);

    ResolveResult SetCurrentPath(string path);

    void Tree(int depth);
}
