namespace Itmo.ObjectOrientedProgramming.Lab2.NotificationDirectory;

public class SoundNotification : INotification
{
    public void Notificate()
    {
        Console.Beep();
    }
}
