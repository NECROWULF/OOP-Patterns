namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.FileSystems.Visitors;

public record FileFileSystemComponent(string Path) : IFileSystemComponent
{
    public void Accept(IFileSystemComponentVisitor visitor)
    {
        visitor.Visit(this);
    }

    public string Name => System.IO.Path.GetFileName(Path);
}
