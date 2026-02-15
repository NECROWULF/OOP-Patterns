using System.Diagnostics;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileMovers;

public class LocalFileMover : IFileMover
{
    public bool MoveFile(string source, string destination)
    {
        if (File.Exists(source))
        {
            while (File.Exists(destination))
            {
                destination = Path.Combine(
                    Path.GetDirectoryName(destination) ?? throw new UnreachableException(),
                    "copy_" + Path.GetFileName(destination));
            }

            File.Move(source, destination, false);
        }
        else
        {
            return false;
        }

        return true;
    }
}
