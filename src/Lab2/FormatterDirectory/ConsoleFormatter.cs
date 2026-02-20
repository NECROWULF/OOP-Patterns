namespace Itmo.ObjectOrientedProgramming.Lab2.FormatterDirectory;

public class ConsoleFormatter : Formatter
{
    public override IFormatter Write(string str)
    {
        Console.Write(str);
        return this;
    }
}
