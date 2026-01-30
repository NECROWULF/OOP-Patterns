using Itmo.ObjectOrientedProgramming.Lab2.ArchiverDirectory;
using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.AdresseeDirectory;

public class ArchiverAdressee : IAdressee
{
    public ArchiverAdressee(IArchiver archiver)
    {
        Archiver = archiver;
    }

    public IArchiver Archiver { get; private set; }

    public void TakeMessage(Message message)
    {
        Archiver.SaveMessage(message);
    }
}
