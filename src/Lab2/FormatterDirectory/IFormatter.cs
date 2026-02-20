using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.FormatterDirectory;

public interface IFormatter
{
    IFormatter WriteLine(Header header);

    IFormatter WriteLine(Body body);

    IFormatter Write(string str);
}
