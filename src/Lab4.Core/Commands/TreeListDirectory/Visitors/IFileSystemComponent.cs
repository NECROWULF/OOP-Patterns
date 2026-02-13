namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeListDirectory.Visitors;

public interface IFileSystemComponent
{
    static IFileSystemComponent? Create(string path)
    {
        if (File.Exists(path))
        {
            return new FileFileSystemComponent(path);
        }

        if (Directory.Exists(path))
        {
            return new DirectoryFileSystemComponent(path);
        }

        return null;
    }

    void Accept(IFileSystemComponentVisitor visitor);
}
