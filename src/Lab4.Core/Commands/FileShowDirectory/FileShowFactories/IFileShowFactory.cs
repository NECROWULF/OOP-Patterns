namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory.FileShowFactories;

public interface IFileShowFactory
{
    FileShow CreateFileShow(string path);
}
