using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.FormatterDirectory;

public static class StringFormatting
{
    public static string Format(this Header header)
    {
        return "#" + header.Value;
    }

    public static string Format(this Body body)
    {
        return body.Value;
    }
}
