namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory;

public class FileShowBuilder
{
    private string? _path = null;
    private TextWriter? _writer = null;

    public FileShowBuilder WithPath(string path)
    {
        _path = path;
        return this;
    }

    public FileShowBuilder WithMode(TextWriter writer)
    {
        _writer = writer;
        return this;
    }

    public CommandBuildResult Build()
    {
        if (_path is null || _writer is null)
        {
            return new CommandBuildResult.Failure("some arguments are invalid");
        }

        return new CommandBuildResult.Success(new FileShow(_path, _writer));
    }
}
