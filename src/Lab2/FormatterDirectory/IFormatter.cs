using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.FormatterDirectory;

public interface IFormatter
{
    IFormatter Write(Header header);

    IFormatter Write(Body body);
}
