using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.ArchiverDirectory;

public class InMemoryArchiver : IArchiver
{
    private readonly HashSet<Message> _messages = [];

    public IReadOnlyCollection<Message> Messages => _messages.ToList().AsReadOnly();

    public void SaveMessage(Message message)
    {
        _messages.Add(message);
    }
}
