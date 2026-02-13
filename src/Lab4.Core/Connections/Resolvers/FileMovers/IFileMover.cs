namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileMovers;

public interface IFileMover
{
    bool MoveFile(string source, string destination);
}
