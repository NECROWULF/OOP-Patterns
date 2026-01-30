using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.ArchiverDirectory;

public class InMemoryArchiver : IArchiver
{
    public LinkedList<Message> Messages { get; } = [];

    public void SaveMessage(Message message)
    {
        Messages.AddLast(message);
    }
}
