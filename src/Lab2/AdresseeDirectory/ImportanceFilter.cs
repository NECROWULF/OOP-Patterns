using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.AdresseeDirectory;

public class ImportanceFilter : IAdressee
{
    public ImportanceFilter(
        IAdressee adressee,
        Importance minimalImportance)
    {
        Adressee = adressee;
        MinimalImportance = minimalImportance;
    }

    public IAdressee Adressee { get; private set; }

    public Importance MinimalImportance { get; private set; }

    public void TakeMessage(Message message)
    {
        if (
            message.Importance.CompareTo(MinimalImportance) != -1)
        {
            Adressee.TakeMessage(message);
        }
    }
}
