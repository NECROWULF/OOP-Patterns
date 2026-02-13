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
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public class Test
{
    [Fact]
    public void ParserConnect()
    {
        ICommand result = Parser.Parse("connect path -m local");
        Assert.Equal(
            new LocalConnect("path"),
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
        ICommand result = Parser.Parse("tree goto path");
        Assert.Equal(new TreeGoto("path"), result);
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
        Assert.Equal(new ConsoleFileShow("path"), result);
    }

    [Fact]
    public void ParserFileMove()
    {
        ICommand result = Parser.Parse("file move SourcePath DestinationPath");
        Assert.Equal(new FileMove("SourcePath", "DestinationPath"), result);
    }

    [Fact]
    public void ParserFileCopy()
    {
        ICommand result = Parser.Parse("file copy SourcePath DestinationPath");
        Assert.Equal(new FileCopy("SourcePath", "DestinationPath"), result);
    }

    [Fact]
    public void ParserFileDelete()
    {
        ICommand result = Parser.Parse("file delete path");
        Assert.Equal(new FileDelete("path"), result);
    }

    [Fact]
    public void ParserFileRename()
    {
        ICommand result = Parser.Parse("file rename path name");
        Assert.Equal(new FileRename("path", "name"), result);
    }
}
