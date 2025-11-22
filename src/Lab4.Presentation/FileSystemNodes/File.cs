namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileSystemNodes;

public class File : IFileSystemNode
{
    public File(IFileSystemNode prevnode)
    {
        Prevnode = prevnode;
    }

    public IFileSystemNode Prevnode { get; }
}
