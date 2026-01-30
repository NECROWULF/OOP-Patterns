using Itmo.ObjectOrientedProgramming.Lab2.AdresseeDirectory;
using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.TopicDirectory;

public class Topic
{
    public string Name { get; set; }

    private readonly List<IAdressee> _adressees;

    public IReadOnlyCollection<IAdressee> Adressees => _adressees.AsReadOnly();

    public Topic(IEnumerable<IAdressee> adressees, string name)
    {
        _adressees = adressees.ToList();
        Name = name;
    }

    public void TakeMessage(Message message)
    {
        foreach (IAdressee adressee in _adressees)
        {
            adressee.TakeMessage(message);
        }
    }
}
