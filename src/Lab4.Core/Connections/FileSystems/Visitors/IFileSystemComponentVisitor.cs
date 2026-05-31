namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.FileSystems.Visitors;

public interface IFileSystemComponentVisitor
{
    void Visit(FileFileSystemComponent component);

    void Visit(DirectoryFileSystemComponent component);
}
