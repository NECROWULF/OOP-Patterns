namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeListDirectory.Visitors;

public interface IFileSystemComponentVisitor
{
    void Visit(FileFileSystemComponent component);

    void Visit(DirectoryFileSystemComponent component);
}
