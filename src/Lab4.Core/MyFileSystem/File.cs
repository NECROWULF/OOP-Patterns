using Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem.Visitors;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem;

public class File : IFileSystemComponent
{
    public File(Filename name, Directory location)
    {
        while (location.FindComponentByName(name) != null)
        {
            name = name.CreateNextName();
        }

        Name = name;
        Location = location;
        location.AddComponent(this);
    }

    public Filename Name { get; set; }

    public Directory Location { get; private set; }

    public void Delete()
    {
        Location.DeleteComponentByLink(this);
    }

    public void Move(Directory destination)
    {
        Location.DeleteComponentByLink(this);
        destination.AddComponent(new File(Name.Copy(), destination));
        Location = destination;
    }

    public void Copy(Directory destination)
    {
        destination.AddComponent(new File(Name.Copy(), destination));
    }

    public void Accept(IFileSystemComponentVisitor visitor)
    {
        visitor.Visit(this);
    }
}
