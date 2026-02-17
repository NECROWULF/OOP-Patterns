namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers.FileRenamers;

public class LocalFileRenamer : IFileRenamer
{
    public ResolveResult RenameFile(string path, string name)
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
                return new ResolveResult.Failure("unexpected error");
            }
        }
        else
        {
            return new ResolveResult.Failure("File not found: " + path);
        }

        return new ResolveResult.Success();
    }
}
