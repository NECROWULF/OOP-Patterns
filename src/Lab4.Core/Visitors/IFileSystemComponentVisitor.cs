namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Visitors;

public interface IFileSystemComponentVisitor
{
    void Visit(MyFileSystem.File file);

    void Visit(MyFileSystem.Directory directory);
}
