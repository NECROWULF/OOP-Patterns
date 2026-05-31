using System.Diagnostics;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileCopiers;

public class LocalFileCopier : IFileCopier
{
    public ResolveResult CopyFile(string sourcePath, string destinationPath)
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
            return new ResolveResult.Failure("File not found: " + sourcePath);
        }

        return new ResolveResult.Success();
    }
}
