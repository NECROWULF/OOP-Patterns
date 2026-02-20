using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.FormatterDirectory;

public class ConsoleFormatter : IFormatter
{
    public IFormatter Write(Header header)
    {
        Console.WriteLine(header.Format());
        return this;
    }

    public IFormatter Write(Body body)
    {
        Console.WriteLine(body.Format());
        return this;
    }
}
