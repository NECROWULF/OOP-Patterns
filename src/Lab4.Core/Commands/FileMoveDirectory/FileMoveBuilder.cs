namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileMoveDirectory;

public class FileMoveBuilder
{
    private string? _sourcePath = null;
    private string? _destinationPath = null;

    public FileMoveBuilder WithSourcePath(string path)
    {
        _sourcePath = path;
        return this;
    }

    public FileMoveBuilder WithDestinationPath(string path)
    {
        _destinationPath = path;
        return this;
    }

    public CommandBuildResult Build()
    {
        if (_sourcePath is null || _destinationPath is null)
        {
            return new CommandBuildResult.Failure("some arguments are missing");
        }

        return new CommandBuildResult.Success(new FileMove(_sourcePath, _destinationPath));
    }
}
