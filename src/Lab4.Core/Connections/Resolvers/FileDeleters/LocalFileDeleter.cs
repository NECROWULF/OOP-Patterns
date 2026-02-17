namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileDeleters;

public class LocalFileDeleter : IFileDeleter
{
    public ResolveResult DeleteFile(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        else
        {
            return new ResolveResult.Failure("File not found: " + path);
        }

        return new ResolveResult.Success();
    }
}
