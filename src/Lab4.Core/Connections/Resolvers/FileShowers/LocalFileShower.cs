namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileShowers;

public class LocalFileShower : IFileShower
{
    public ResolveResult ShowFile(string path, TextWriter writer)
    {
        if (File.Exists(path))
        {
            writer.WriteLine(File.ReadAllText(path));
        }
        else
        {
            return new ResolveResult.Failure("File not found");
        }

        return new ResolveResult.Success();
    }
}
