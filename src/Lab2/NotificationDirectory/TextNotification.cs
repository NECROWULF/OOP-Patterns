namespace Itmo.ObjectOrientedProgramming.Lab2.NotificationDirectory;

public class TextNotification : INotification
{
    public string Notificationtext { get; init; }

    public TextNotification(string notificationtext)
    {
        Notificationtext = notificationtext;
    }

    public void Notificate()
    {
        Console.WriteLine(Notificationtext);
    }
}
