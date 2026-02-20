using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.FormatterDirectory;

public abstract class Formatter : IFormatter
{
    public IFormatter WriteLine(Header header)
    {
        return Write(header.Value + "\n");
    }

    public IFormatter WriteLine(Body body)
    {
        return Write(body.Value + "\n");
    }

    public abstract IFormatter Write(string str);
}
