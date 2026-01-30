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
    public void UnReadMessage()
    {
        var user = new User();
        var message = new Message(new Header(string.Empty), new Body(string.Empty), Importance.High());
        user.TakeMessage(message);
        Assert.Empty(user.ReadMessages);
        Assert.Single(user.UnReadMessages);
    }

    [Fact]
    public void ReadMessage()
    {
        var user = new User();
        var message = new Message(new Header(string.Empty), new Body(string.Empty), Importance.High());
        user.TakeMessage(message);
        user.ReadMessage(message);
        Assert.Empty(user.UnReadMessages);
        Assert.Single(user.ReadMessages);
    }

    [Fact]
    public void DoubleReadMessage()
    {
        var user = new User();
        var message = new Message(new Header(string.Empty), new Body(string.Empty), Importance.High());
        user.TakeMessage(message);
        user.ReadMessage(message);
        try
        {
            user.ReadMessage(message);
        }
        catch (Exception)
        {
            return;
        }

        Assert.True(false);
    }

    [Fact]
    public void ImportanceFilter1()
    {
        IAdressee mockAdressee = Substitute.For<IAdressee>();
        var adressee = new ImportanceFilter(mockAdressee, Importance.High());
        var message = new Message(new Header(string.Empty), new Body(string.Empty), Importance.Low());
        adressee.TakeMessage(message);
        mockAdressee.DidNotReceive().TakeMessage(message);
    }

    [Fact]
    public void Logging()
    {
        IAdressee mockAdressee = Substitute.For<IAdressee>();
        TextWriter mockTextWriter = Substitute.For<TextWriter>();
        var adressee = new LoggerAdressee(mockAdressee, mockTextWriter);
        var message = new Message(new Header(string.Empty), new Body(string.Empty), Importance.Low());
        adressee.TakeMessage(message);
        mockTextWriter.Received(1).WriteLine(Arg.Any<string>());
    }

    [Fact]
    public void Formatting()
    {
        TextWriter mockTextWriter = Substitute.For<TextWriter>();
        var formatter = new FileFormatter(mockTextWriter);
        var message = new Message(new Header(string.Empty), new Body(string.Empty), Importance.Low());
        var archiver = new FormattingArchiver(formatter);
        archiver.SaveMessage(message);
        mockTextWriter.Received(2).WriteLine(Arg.Any<string>());
    }

    [Fact]
    public void ImportanceFilter2()
    {
        var user = new User();
        var message = new Message(new Header(string.Empty), new Body(string.Empty), Importance.Low());
        var noFilter = new UserAdressee(user);
        var hasFilter = new ImportanceFilter(new UserAdressee(user), Importance.High());

        noFilter.TakeMessage(message);
        hasFilter.TakeMessage(message);

        Assert.Single(user.UnReadMessages);
    }
}
