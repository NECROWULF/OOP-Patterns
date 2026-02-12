using Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileDeleteDirectory;

public record FileDelete(Path Path) : ICommand
{
    public void Execute()
    {
        IFileSystemComponent? file = Path.GetFileSystemComponent();
        if (file == null)
        {
            Console.WriteLine("The path is invalid.");
        }
        else
        {
            file.Delete();
        }
    }
}
