namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileDeleters;

public class LocalFileDeleter : IFileDeleter
{
    public bool DeleteFile(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        else
        {
            return false;
        }

        return true;
    }
}
