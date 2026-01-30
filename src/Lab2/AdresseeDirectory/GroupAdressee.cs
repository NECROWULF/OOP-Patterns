using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;
using System.Collections.ObjectModel;

namespace Itmo.ObjectOrientedProgramming.Lab2.AdresseeDirectory;

public class GroupAdressee : IAdressee
{
    public GroupAdressee(IEnumerable<IAdressee> adresses)
    {
        _adressees = adresses.ToList();
    }

    private readonly List<IAdressee> _adressees;

    public ReadOnlyCollection<IAdressee> Adressees => _adressees.AsReadOnly();

    public void TakeMessage(Message message)
    {
        foreach (IAdressee adressee in _adressees)
        {
            adressee.TakeMessage(message);
        }
    }
}
