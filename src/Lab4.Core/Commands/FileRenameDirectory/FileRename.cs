using Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileRenameDirectory;

public record FileRename(Path Path, Filename Filename) : ICommand
{
    public void Execute()
    {
        IFileSystemComponent? file = Path.GetFileSystemComponent();
        if (file is null)
        {
            Console.WriteLine("invalid file path");
        }
        else
        {
            Filename newFilename = Filename;
            while (file.Location.FileSystemComponents
                   .All(fileSystemComponent => fileSystemComponent.Name != newFilename))
            {
                newFilename = newFilename.CreateNextName();
            }

            file.Name = newFilename;
        }
    }
}
