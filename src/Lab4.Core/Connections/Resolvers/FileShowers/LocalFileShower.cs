namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileShowers;

public class LocalFileShower : IFileShower
{
    public bool ShowFile(string path, TextWriter writer)
    {
        if (File.Exists(path))
        {
            writer.WriteLine(File.ReadAllText(path));
        }
        else
        {
            return false;
        }

        return true;
    }
}
