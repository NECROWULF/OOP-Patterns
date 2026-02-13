namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileRenamers;

public class LocalFileRenamer : IFileRenamer
{
    public bool RenameFile(string path, string name)
    {
        if (File.Exists(path))
        {
            string? directory = Path.GetDirectoryName(path);
            if (directory != null)
            {
                while (File.Exists(Path.Combine(directory, name)))
                {
                    name = "copy_" + name;
                }

                File.Move(path, Path.Combine(directory, name));
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }

        return true;
    }
}
