namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.FileSystems;

public interface IFileSystem
{
    bool MoveFile(string source, string destination);

    bool CopyFile(string source, string destination);

    bool DeleteFile(string path);

    bool ShowFile(string path, TextWriter writer);

    bool RenameFile(string path, string name);

    bool SetCurrentPath(string path);

    void Tree(int depth);
}
