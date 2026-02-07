using Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem.Visitors;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem;

public interface IFileSystemComponent
{
    Filename Name { get; set; }

    Directory Location { get; }

    void Delete();

    void Move(Directory destination);

    void Copy(Directory destination);

    void Accept(IFileSystemComponentVisitor visitor);
}
