namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileShowers;

public interface IFileShower
{
    bool ShowFile(string path, TextWriter writer);
}
