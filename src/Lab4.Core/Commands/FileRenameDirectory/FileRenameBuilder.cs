namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileRenameDirectory;

public class FileRenameBuilder
{
    private string? _path = null;
    private string? _name = null;

    public FileRenameBuilder WithPath(string path)
    {
        _path = path;
        return this;
    }

    public FileRenameBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public CommandBuildResult Build()
    {
        if (_path is null || _name is null)
        {
            return new CommandBuildResult.Failure("some arguments are missing");
        }

        return new CommandBuildResult.Success(new FileRename(_path, _name));
    }
}
