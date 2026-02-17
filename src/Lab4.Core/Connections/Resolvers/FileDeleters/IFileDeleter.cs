namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileDeleters;

public interface IFileDeleter
{
    ResolveResult DeleteFile(string path);
}
