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
        // arrange and act
        ICommand result = Parser.Parse("connect path -m local");

        // assert
        Assert.Equal(
            new LocalConnect("path"),
            result);
    }

    [Fact]
    public void ParserDisconnect()
    {
        // arrange and act
        ICommand result = Parser.Parse("disconnect");

        // assert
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
        // arrange and act
        ICommand result = Parser.Parse("tree list -d 3");

        // assert
        Assert.Equal(new TreeList(new TreeListDepth(3)), result);
    }

    [Fact]
    public void ParserFileShow()
    {
        // arrange and act
        ICommand result = Parser.Parse("file show path -m console");

        // assert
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
        // arrange and act
        ICommand result = Parser.Parse("file copy SourcePath DestinationPath");

        // assert
        Assert.Equal(new FileCopy("SourcePath", "DestinationPath"), result);
    }

    [Fact]
    public void ParserFileDelete()
    {
        // arrange and act
        ICommand result = Parser.Parse("file delete path");

        // assert
        Assert.Equal(new FileDelete("path"), result);
    }

    [Fact]
    public void ParserFileRename()
    {
        // arrange and act
        ICommand result = Parser.Parse("file rename path name");

        // assert
        Assert.Equal(new FileRename("path", "name"), result);
    }
}
