using Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory;

public record ConsoleFileShow(Path Path) : FileShow(Path)
{
    public override void Execute()
    {
        IFileSystemComponent? file = Path.GetFileSystemComponent();
        if (file is null)
        {
            Console.WriteLine("invalid path");
        }
        else
        {
            // TODO
        }
    }
}
