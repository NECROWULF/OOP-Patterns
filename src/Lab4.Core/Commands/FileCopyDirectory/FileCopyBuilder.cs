namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCopyDirectory;

public class FileCopyBuilder
{
    private string? _sourcePath = null;
    private string? _destinationPath = null;

    public FileCopyBuilder WithSourcePath(string path)
    {
        _sourcePath = path;
        return this;
    }

    public FileCopyBuilder WithDestinationPath(string path)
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
