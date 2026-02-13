namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileMovers;

public class LocalFileMover : IFileMover
{
    public bool MoveFile(string source, string destination)
    {
        if (File.Exists(source))
        {
            File.Move(source, destination, false);
        }
        else
        {
            return false;
        }

        return true;
    }
}
