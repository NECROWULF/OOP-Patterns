using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.DisconnectDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCopyDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileDeleteDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileMoveDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileRenameDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeGotoDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeListDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem.Visitors;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser;
using Xunit;
using Directory = Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem.Directory;
using File = Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem.File;
using Path = Itmo.ObjectOrientedProgramming.Lab4.Core.Path;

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
    public void ParserConnect()
    {
        ICommand result = Parser.Parse("connect path -m local");
        Assert.Equal(
            new LocalConnect(new Path("path")),
            result);
    }

    [Fact]
    public void ParserDisconnect()
    {
        ICommand result = Parser.Parse("disconnect");
        Assert.Equal(new Disconnect(), result);
    }

    [Fact]
    public void ParserTreeGoto()
    {
        ICommand result = Parser.Parse("tree goto path and turn on gay porn");
        Assert.Equal(new TreeGoto(new Path("path")), result);
    }

    [Fact]
    public void ParserTreeList()
    {
        ICommand result = Parser.Parse("tree list -d 3");
        Assert.Equal(new TreeList(new TreeListDepth(3)), result);
    }

    [Fact]
    public void ParserFileShow()
    {
        ICommand result = Parser.Parse("file show path -m console");
        Assert.Equal(new ConsoleFileShow(new Path("path")), result);
    }

    [Fact]
    public void ParserFileMove()
    {
        ICommand result = Parser.Parse("file move SourcePath DestinationPath");
        Assert.Equal(new FileMove(new Path("SourcePath"), new Path("DestinationPath")), result);
    }

    [Fact]
    public void ParserFileCopy()
    {
        ICommand result = Parser.Parse("file copy SourcePath DestinationPath");
        Assert.Equal(new FileCopy(new Path("SourcePath"), new Path("DestinationPath")), result);
    }

    [Fact]
    public void ParserFileDelete()
    {
        ICommand result = Parser.Parse("file delete path");
        Assert.Equal(new FileDelete(new Path("path")), result);
    }

    [Fact]
    public void ParserFileRename()
    {
        ICommand result = Parser.Parse("file rename path name");
        Assert.Equal(new FileRename(new Path("path"), new Filename("name")), result);
    }
}
