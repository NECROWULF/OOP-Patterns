namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileSystemNodes;

public class Directory : IFileSystemNode
{
    private ICollection<IFileSystemNode> NextNodes { get; set; }

    public Directory(IFileSystemNode prevnode)
    {
        Prevnode = prevnode;
        NextNodes = new List<IFileSystemNode>();
    }

    public void IWantToBeDeleted() // it wants to be deleted
    {
        ICollection<IFileSystemNode> fileSystemNodes = NextNodes;
    }

    // if somebody hasn't understood, it wants to be deleted
    public IFileSystemNode Prevnode { get; }
}
