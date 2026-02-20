namespace Itmo.ObjectOrientedProgramming.Lab2.FormatterDirectory;

public class FileFormatter : Formatter
{
    public TextWriter File { get; init; }

    public FileFormatter(TextWriter file)
    {
        File = file;
    }

    public override IFormatter Write(string str)
    {
        File.Write(str);
        return this;
    }
}
