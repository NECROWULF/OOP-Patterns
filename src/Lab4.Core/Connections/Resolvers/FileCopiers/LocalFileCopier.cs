namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileCopiers;

public class LocalFileCopier : IFileCopier
{
    public bool CopyFile(string sourcePath, string destinationPath)
    {
        if (File.Exists(sourcePath))
        {
            File.Copy(sourcePath, destinationPath, false);
        }
        else
        {
            return false;
        }

        return true;
    }
}
