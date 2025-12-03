namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public class Directory : FileSystemComponent, IDirectory
{
    private readonly List<IFileSystemComponent> _fileSystemComponents;

    public Directory(Filename name, Directory location) : base(name, location)
    {
        _fileSystemComponents = new List<IFileSystemComponent>();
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
        _fileSystemComponents.Remove(fileSystemComponent);
    }

    public IFileSystemComponent? FindFileSystemComponentByName(Filename name)
    {
        foreach (IFileSystemComponent file in _fileSystemComponents)
        {
            if (file.Name == name)
            {
                return file;
            }
        }

        return null;
    }
}
