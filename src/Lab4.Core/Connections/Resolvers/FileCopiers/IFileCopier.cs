namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileCopiers;

public interface IFileCopier
{
    bool CopyFile(string sourcePath, string destinationPath);
}
