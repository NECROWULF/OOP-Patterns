namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public abstract class FileSystemComponentHolder
{
    public Dictionary<Filename, IFileSystemComponent> FileSystemComponents { get; private set; }

    protected FileSystemComponentHolder()
    {
        FileSystemComponents = new Dictionary<Filename, IFileSystemComponent>();
    }

    public void AddFileSystemComponent(IFileSystemComponent fileSystemComponent)
    {
        while (FindFileSystemComponentByName(fileSystemComponent.Name) != null)
        {
            fileSystemComponent.Name = fileSystemComponent.Name.CreateCopyName();
        }
    }

    public void DeleteFileSystemComponent(IFileSystemComponent fileSystemComponent)
    {
        FileSystemComponents.Remove(fileSystemComponent.Name);
    }

    public IFileSystemComponent? FindFileSystemComponentByName(Filename name)
    {
        return FileSystemComponents[name];
    }
}
