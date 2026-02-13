namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileRenamers;

public interface IFileRenamer
{
    bool RenameFile(string path, string name);
}
