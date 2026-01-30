using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.FormatterDirectory;

public class FileFormatter : Formatter
{
    public TextWriter File { get; init; }

    public FileFormatter(TextWriter file)
    {
        File = file;
    }

    public override void WriteHeader(Header header)
    {
        File.WriteLine($"#{header.Value}");
    }

    public override void WriteBody(Body body)
    {
        File.WriteLine($"{body.Value}");
    }
}
