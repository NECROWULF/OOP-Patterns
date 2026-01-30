using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;
using Itmo.ObjectOrientedProgramming.Lab2.UserDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.AdresseeDirectory;

public class UserAdressee : IAdressee
{
    public UserAdressee(User user)
    {
        User = user;
    }

    public User User { get; private set; }

    public void TakeMessage(Message message)
    {
        User.TakeMessage(message);
    }
}
