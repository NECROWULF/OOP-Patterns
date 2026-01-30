using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.AdresseeDirectory;

public class LoggerAdressee : IAdressee
{
    public LoggerAdressee(IAdressee adressee, TextWriter textWriter)
    {
        Adressee = adressee;
        TextWriter = textWriter;
    }

    public LoggerAdressee(IAdressee adressee)
    {
        Adressee = adressee;
        TextWriter = Console.Out;
    }

    public IAdressee Adressee { get; private set; }

    public TextWriter TextWriter { get; private set; }

    public void TakeMessage(Message message)
    {
        Adressee.TakeMessage(message);
        TextWriter.WriteLine($"Adressee: {Adressee}. Message: {message}");
    }
}
