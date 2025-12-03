namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public interface IDirectory
{
    void AddFileSystemComponent(IFileSystemComponent fileSystemComponent);

    void DeleteFileSystemComponent(IFileSystemComponent fileSystemComponent);

    IFileSystemComponent? FindFileSystemComponentByName(Filename name);
}
