namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeGotoDirectory;

public class TreeGotoBuilder
{
    private string? _path = null;

    public TreeGotoBuilder WithPath(string path)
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

        return new CommandBuildResult.Success(new TreeGoto(_path));
    }
}
