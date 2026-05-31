namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileCopiers;

public interface IFileCopier
{
    ResolveResult CopyFile(string sourcePath, string destinationPath);
}
