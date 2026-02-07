namespace Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem.Visitors;

public interface IFileSystemComponentVisitor
{
    void Visit(MyFileSystem.File file);

    void Visit(MyFileSystem.Directory directory);
}
