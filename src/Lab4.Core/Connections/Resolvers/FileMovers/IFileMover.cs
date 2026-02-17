namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileMovers;

public interface IFileMover
{
    ResolveResult MoveFile(string source, string destination);
}
