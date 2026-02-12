namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCopyDirectory;

public class FileCopyBuilder
{
    private Path? _sourcePath = null;
    private Path? _destinationPath = null;

    public FileCopyBuilder WithSourcePath(Path path)
    {
        _sourcePath = path;
        return this;
    }

    public FileCopyBuilder WithDestinationPath(Path path)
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

        return new CommandBuildResult.Success(new FileCopy(_sourcePath, _destinationPath));
    }
}
