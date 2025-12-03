using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public class Test
{
    [Fact]
    public void CopyFilename()
    {
        var filename = new Filename("abracadabra.txt");
        Filename copyFilename = filename.CreateCopyName();

        Assert.Equal("abracadabra(1).txt", copyFilename.Name);
    }

    [Fact]
    public void CopyCopyFileName()
    {
        var filename = new Filename("abracadabra(1).txt");
        Filename copyFilename = filename.CreateCopyName();

        Assert.Equal("abracadabra(2).txt", copyFilename.Name);
    }
}
