using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.FormatterDirectory;

public interface IFormatter
{
    void Write(Message message);

    void WriteHeader(Header header);

    void WriteBody(Body body);
}
