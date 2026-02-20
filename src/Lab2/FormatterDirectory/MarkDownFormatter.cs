using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.FormatterDirectory;

public class MarkDownFormatter : IFormatter
{
    private readonly IFormatter _formatter;

    public MarkDownFormatter(IFormatter formatter)
    {
        _formatter = formatter;
    }

    public IFormatter WriteLine(Header header)
    {
        return _formatter
            .Write("#")
            .WriteLine(header);
    }

    public IFormatter WriteLine(Body body)
    {
        return _formatter.WriteLine(body);
    }

    public IFormatter Write(string str)
    {
        return _formatter.Write(str);
    }
}
