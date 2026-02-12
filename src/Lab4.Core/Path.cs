using Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core;

public record Path(string Value)
{
    public IFileSystemComponent? GetFileSystemComponent()
    {
        return null;
    }
}
