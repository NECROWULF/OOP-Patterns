namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileDeleteDirectory;

public class FileDeleteBuilder
{
    private string? _path = null;

    public FileDeleteBuilder WithPath(string path)
    {
        _path = path;
        return this;
    }

    public CommandBuildResult Build()
    {
        if (_path is null)
        {
            return new CommandBuildResult.Failure("some arguments are missing");
        }

        return new CommandBuildResult.Success(new FileDelete(_path));
    }
}
