using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory.FileShowFactories;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory;

public class FileShowBuilder
{
    private string? _path = null;
    private IFileShowFactory? _factory = null;

    public FileShowBuilder WithPath(string path)
    {
        _path = path;
        return this;
    }

    public FileShowBuilder WithMode(IFileShowFactory factory)
    {
        _factory = factory;
        return this;
    }

    public CommandBuildResult Build()
    {
        if (_path is null || _factory is null)
        {
            return new CommandBuildResult.Failure("some arguments are invalid");
        }

        return new CommandBuildResult.Success(_factory.CreateFileShow(_path));
    }
}
