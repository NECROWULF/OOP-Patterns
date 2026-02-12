using Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem;
using Directory = Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem.Directory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileMoveDirectory;

public record FileMove(Path SourcePath, Path DestinationPath) : ICommand
{
    public void Execute()
    {
        IFileSystemComponent? source = SourcePath.GetFileSystemComponent();
        IFileSystemComponent? destination = DestinationPath.GetFileSystemComponent();
        if (source is null || destination is null)
        {
            Console.WriteLine("invalid Source or Destination paths");
            return;
        }

        if (destination is Directory directory)
        {
            source.Move(directory);
        }
        else
        {
            Console.WriteLine("Destination must be directory");
        }
    }
}
