using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;
using Itmo.ObjectOrientedProgramming.Lab2.NotificationDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.AdresseeDirectory;

public class NotificationAdressee : IAdressee
{
    public NotificationAdressee(INotification notification, IEnumerable<string> bannedWords)
    {
        Notification = notification;
        BannedWords = bannedWords.ToList();
    }

    public INotification Notification { get; private set; }

    public ICollection<string> BannedWords { get; private set; }

    public void TakeMessage(Message message)
    {
        foreach (string word in message.Body.Value.Split(" "))
        {
            if (BannedWords.Contains(word))
            {
                Notification.Notificate();
                return;
            }
        }
    }
}
