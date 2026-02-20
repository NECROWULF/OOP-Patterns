using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.FormatterDirectory;

public class FileFormatter : IFormatter
{
    public TextWriter File { get; init; }

    public FileFormatter(TextWriter file)
    {
        File = file;
    }

    public IFormatter Write(Header header)
    {
        File.WriteLine(header.Format());
        return this;
    }

    public IFormatter Write(Body body)
    {
        File.WriteLine(body.Format());
        return this;
    }
}
