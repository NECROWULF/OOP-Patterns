namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileShowers;

public interface IFileShower
{
    ResolveResult ShowFile(string path, TextWriter writer);
}
