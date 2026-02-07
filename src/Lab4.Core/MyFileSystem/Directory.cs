using Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem.Visitors;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem;

public class Directory : IFileSystemComponent
{
    private readonly List<IFileSystemComponent> _fileSystemComponents;

    public IReadOnlyCollection<IFileSystemComponent> FileSystemComponents => _fileSystemComponents.AsReadOnly();

    public Directory(Filename name, Directory location)
    {
        while (location.FindComponentByName(name) != null)
        {
            name = name.CreateNextName();
        }

        Name = name;
        Location = location;
        _fileSystemComponents = new List<IFileSystemComponent>();
        location.AddComponent(this);
    }

    public Directory(Filename name)
    {
        Name = name;
        Location = this;
        _fileSystemComponents = new List<IFileSystemComponent>();
    }

    public Filename Name { get; set; }

    public Directory Location { get; private set; }

    public void Delete()
    {
        foreach (IFileSystemComponent file in _fileSystemComponents)
        {
            file.Delete();
        }

        Location.DeleteComponentByLink(this);
    }

    public void Move(Directory destination)
    {
        Location.DeleteComponentByLink(this);
        destination.AddComponent(this);
        Location = destination;
    }

    public void Copy(Directory destination)
    {
        var copy = new Directory(Name.Copy(), destination);
        foreach (IFileSystemComponent fileSystemComponent in _fileSystemComponents)
        {
            fileSystemComponent.Copy(copy);
        }
    }

    public IFileSystemComponent? FindComponentByName(Filename name)
    {
        foreach (IFileSystemComponent fileSystemComponent in _fileSystemComponents)
        {
            if (fileSystemComponent.Name.Equals(name))
            {
                return fileSystemComponent;
            }
        }

        return null;
    }

    public void DeleteComponentByLink(IFileSystemComponent fileSystemComponent)
    {
        _fileSystemComponents.Remove(fileSystemComponent);
    }

    public void AddComponent(IFileSystemComponent fileSystemComponent)
    {
        while (FindComponentByName(fileSystemComponent.Name) != null)
        {
            fileSystemComponent.Name = fileSystemComponent.Name.CreateNextName();
        }

        _fileSystemComponents.Add(fileSystemComponent);
    }

    public void Accept(IFileSystemComponentVisitor visitor)
    {
        visitor.Visit(this);
    }
}
