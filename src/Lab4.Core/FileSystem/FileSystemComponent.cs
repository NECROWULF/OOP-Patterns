namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public abstract class FileSystemComponent : IFileSystemComponent
{
    protected FileSystemComponent(Filename name, Directory location)
    {
        Location = location;
        Name = name;
    }

    public Filename Name { get; set; }

    public virtual Directory Location { get; set; }

    public void Delete()
    {
        Location.DeleteFileSystemComponent(this);
    }

    public void Move(Directory destination)
    {
        throw new NotImplementedException();
    }

    public void Show()
    {
        throw new NotImplementedException();
    }

    public IFileSystemComponent Copy(Directory destination)
    {
        throw new NotImplementedException();
    }
}
