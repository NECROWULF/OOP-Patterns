namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileMoveDirectory;

public class FileMoveBuilder
{
    private Path? _sourcePath = null;
    private Path? _destinationPath = null;

    public FileMoveBuilder WithSourcePath(Path path)
    {
        _sourcePath = path;
        return this;
    }

    public FileMoveBuilder WithDestinationPath(Path path)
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
