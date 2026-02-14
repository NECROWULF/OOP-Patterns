namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory.FileShowFactories;

public class ConsoleFileShowFactory : IFileShowFactory
{
    public FileShow CreateFileShow(string path)
    {
        return new ConsoleFileShow(path);
    }
}
