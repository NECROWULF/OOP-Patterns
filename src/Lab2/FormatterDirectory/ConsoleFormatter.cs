using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.FormatterDirectory;

public class ConsoleFormatter : Formatter
{
    public override void WriteHeader(Header header)
    {
        Console.WriteLine($"#{header.Value}");
    }

    public override void WriteBody(Body body)
    {
        Console.WriteLine($"{body.Value}");
    }
}
