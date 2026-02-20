using Itmo.ObjectOrientedProgramming.Lab2.AdresseeDirectory;
using Itmo.ObjectOrientedProgramming.Lab2.ArchiverDirectory;
using Itmo.ObjectOrientedProgramming.Lab2.FormatterDirectory;
using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;
using Itmo.ObjectOrientedProgramming.Lab2.UserDirectory;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests;

public class Test
{
    [Fact]
    public void UnreadMessage()
    {
        // arrange
        var user = new User();
        var message = new Message(new Header(string.Empty), new Body(string.Empty), Importance.High());

        // act
        user.TakeMessage(message);

        // assert
        Assert.Empty(user.ReadMessages);
        Assert.Single(user.UnReadMessages);
    }

    [Fact]
    public void ReadMessage()
    {
        // arrange
        var user = new User();
        var message = new Message(new Header(string.Empty), new Body(string.Empty), Importance.High());

        // act
        user.TakeMessage(message);
        user.ReadMessage(message);

        // assert
        Assert.Empty(user.UnReadMessages);
        Assert.Single(user.ReadMessages);
    }

    [Fact]
    public void DoubleReadMessage()
    {
        // arrange
        var user = new User();
        var message = new Message(new Header(string.Empty), new Body(string.Empty), Importance.High());
        bool exceptionThrew = false;

        // act
        user.TakeMessage(message);
        user.ReadMessage(message);
        try
        {
            user.ReadMessage(message);
        }
        catch (Exception)
        {
            exceptionThrew = true;
        }

        // assert
        Assert.True(exceptionThrew);
    }

    [Fact]
    public void ImportanceFilter1()
    {
        // arrange
        IAdressee mockAdressee = Substitute.For<IAdressee>();
        var adressee = new ImportanceFilter(mockAdressee, Importance.High());
        var message = new Message(new Header(string.Empty), new Body(string.Empty), Importance.Low());

        // act
        adressee.TakeMessage(message);

        // assert
        mockAdressee.DidNotReceive().TakeMessage(message);
    }

    [Fact]
    public void Logging()
    {
        // arrange
        IAdressee mockAdressee = Substitute.For<IAdressee>();
        TextWriter mockTextWriter = Substitute.For<TextWriter>();
        var adressee = new LoggerAdressee(mockAdressee, mockTextWriter);
        var message = new Message(new Header(string.Empty), new Body(string.Empty), Importance.Low());

        // act
        adressee.TakeMessage(message);

        // assert
        mockTextWriter.Received(1).WriteLine(Arg.Any<string>());
    }

    [Fact]
    public void Formatting()
    {
        // arrange
        TextWriter mockTextWriter = Substitute.For<TextWriter>();
        var formatter = new FileFormatter(mockTextWriter);
        var message = new Message(new Header(string.Empty), new Body(string.Empty), Importance.Low());
        var archiver = new FormattingArchiver(formatter);

        // act
        archiver.SaveMessage(message);

        // assert
        mockTextWriter.Received(2).WriteLine(Arg.Any<string>());
    }

    [Fact]
    public void ImportanceFilter2()
    {
        // arrange
        var user = new User();
        var message = new Message(new Header(string.Empty), new Body(string.Empty), Importance.Low());
        var noFilter = new UserAdressee(user);
        var hasFilter = new ImportanceFilter(new UserAdressee(user), Importance.High());

        // act
        noFilter.TakeMessage(message);
        hasFilter.TakeMessage(message);

        // assert
        Assert.Single(user.UnReadMessages);
    }

    [Fact]
    public void DoubleAdressee()
    {
        // arrange
        var user = new User();
        var message = new Message(new Header(string.Empty), new Body(string.Empty), Importance.Low());
        var adressee1 = new UserAdressee(user);
        var adressee2 = new UserAdressee(user);

        // act
        adressee1.TakeMessage(message);
        adressee2.TakeMessage(message);
        user.ReadMessage(message);

        // assert
        Assert.Empty(user.UnReadMessages);
    }
}
