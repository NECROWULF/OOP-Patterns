using Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem;
using Directory = Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem.Directory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCopyDirectory;

public record FileCopy(Path SourcePath, Path DestinationPath) : ICommand
{
    public void Execute()
    {
        IFileSystemComponent? source = SourcePath.GetFileSystemComponent();
        IFileSystemComponent? destination = DestinationPath.GetFileSystemComponent();
        if (source is null || destination is null)
        {
            Console.WriteLine("Source and Destination paths must be specified");
            return;
        }

        if (destination is Directory directory)
        {
            source.Copy(directory);
        }
        else
        {
            Console.WriteLine("Destination paths must be directory");
        }
    }
}
