namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeListDirectory.Visitors;

public record DirectoryFileSystemComponent(string Path) : IFileSystemComponent
{
    public void Accept(IFileSystemComponentVisitor visitor)
    {
        visitor.Visit(this);
    }

    public string Name => System.IO.Path.GetFileName(Path);

    public IEnumerable<IFileSystemComponent> EnumerateEntries()
    {
        return Directory.EnumerateFileSystemEntries(Path).Select(path => IFileSystemComponent.Create(path) ?? throw new DirectoryNotFoundException());
    }
}
