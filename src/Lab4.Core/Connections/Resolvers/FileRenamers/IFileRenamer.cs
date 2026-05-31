namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileRenamers;

public interface IFileRenamer
{
    ResolveResult RenameFile(string path, string name);
}
