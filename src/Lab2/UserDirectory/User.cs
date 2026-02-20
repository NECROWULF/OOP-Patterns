using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;
using System.Collections.ObjectModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.UserDirectory;

public class User
{
    public User() : this(new UserID()) { }

    private User(UserID id)
    {
        Id = id;
    }

    public UserID Id { get; private set; }

    private readonly HashSet<Message> _readMessages = [];
    private readonly HashSet<Message> _unreadMessages = [];

    public ReadOnlyCollection<Message> ReadMessages => _readMessages.ToList().AsReadOnly();

    public ReadOnlyCollection<Message> UnReadMessages => _unreadMessages.ToList().AsReadOnly();

    public void TakeMessage(Message message)
    {
        _unreadMessages.Add(message);
    }

    public ReadMessageResult ReadMessage(Message message)
    {
        if (_unreadMessages.Remove(message))
        {
            _readMessages.Add(message);
            return new ReadMessageResult.Success();
        }
        else
        {
            return new ReadMessageResult
                .Failure("message has already been read or wasn't sent to user");
        }
    }
}
