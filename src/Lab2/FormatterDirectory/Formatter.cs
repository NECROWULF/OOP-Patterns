using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.FormatterDirectory;

public abstract class Formatter : IFormatter
{
    public void Write(Message message)
    {
        WriteHeader(message.Header);
        WriteBody(message.Body);
    }

    public abstract void WriteHeader(Header header);

    public abstract void WriteBody(Body body);
}
