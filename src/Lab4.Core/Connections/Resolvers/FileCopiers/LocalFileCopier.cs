using System.Diagnostics;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileCopiers;

public class LocalFileCopier : IFileCopier
{
    public bool CopyFile(string sourcePath, string destinationPath)
    {
        if (File.Exists(sourcePath))
        {
            while (File.Exists(destinationPath))
            {
                destinationPath = Path.Combine(
                    Path.GetDirectoryName(destinationPath) ?? throw new UnreachableException(),
                    "copy_" + Path.GetFileName(destinationPath));
            }

            File.Copy(sourcePath, destinationPath, false);
        }
        else
        {
            return false;
        }

        return true;
    }
}
