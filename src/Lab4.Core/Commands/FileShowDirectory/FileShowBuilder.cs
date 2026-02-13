using System.Diagnostics;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory;

public class FileShowBuilder
{
    private string? _path = null;
    private FileShowMode? _mode = null;

    public FileShowBuilder WithPath(string path)
    {
        _path = path;
        return this;
    }

    public FileShowBuilder WithMode(FileShowMode mode)
    {
        _mode = mode;
        return this;
    }

    public CommandBuildResult Build()
    {
        if (_path is null || _mode is null)
        {
            return new CommandBuildResult.Failure("some arguments are missing");
        }

        FileShow command = _mode switch
        {
            FileShowMode.Console => new ConsoleFileShow(_path),
            _ => throw new UnreachableException(),
        };
        return new CommandBuildResult.Success(command);
    }
}
