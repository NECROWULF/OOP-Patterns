namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public class Directory : FileSystemComponentHolder, IFileSystemComponent
{
    public Directory(Filename name, Directory location)
    {
        Name = name;
        Location = location;
    }

    public Filename Name { get; set; }

    public Directory Location { get; }

    public void Delete()
    {
        foreach (KeyValuePair<Filename, IFileSystemComponent> kv in FileSystemComponents)
        {
            kv.Value.Delete();
        }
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
