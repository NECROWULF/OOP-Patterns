using Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem.Visitors;
using Xunit;
using Directory = Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem.Directory;
using File = Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem.File;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public class Test
{
    [Fact]
    public void CopyFilename()
    {
        var filename = new Filename("abracadabra.txt");
        Filename copyFilename = filename.CreateNextName();

        Assert.Equal("abracadabra(1).txt", copyFilename.Value);
    }

    [Fact]
    public void CopyCopyFileName()
    {
        var filename = new Filename("abracadabra(1).txt");
        Filename copyFilename = filename.CreateNextName();

        Assert.Equal("abracadabra(2).txt", copyFilename.Value);
    }

    [Fact]
    public void TreeListTest()
    {
        var writer = new StreamWriter("TreeListTest.txt"); // check it manually
        var root = new Directory(new Filename("root"));
        var dir1 = new Directory(new Filename("dir1"), root);
        var dir2 = new Directory(new Filename("dir2"), root);
        var file0 = new File(new Filename("file1"), root);
        var file2 = new File(new Filename("file2"), dir2);
        var file1 = new File(new Filename("file1"), dir1);
        var file3 = new File(new Filename("file3"), dir1);
        var file4 = new File(new Filename("file4"), dir2);
        var dir3 = new Directory(new Filename("dir3"), dir1);
        var dir4 = new Directory(new Filename("dir4"), dir3);
        var file5 = new File(new Filename("file5"), dir4);
        root.Accept(new ShowTreeVisitorBuilder()
            .WithTextWriter(writer)
            .WithDepth(10).Build());
        writer.Flush();
    }

    [Fact]
    public void CheckParser()
    {
    }
}
