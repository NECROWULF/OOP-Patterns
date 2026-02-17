using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory;

public class ConnectBuilder
{
    public string? Path { get; private set; }

    public IFileSystemFactory FileSystemFactory { get; private set; } = new LocalFileSystemFactory();

    public ConnectBuilder WithPath(string path)
    {
        Path = path;
        return this;
    }

    public ConnectBuilder WithMode(IFileSystemFactory factory)
    {
        FileSystemFactory = factory;
        return this;
    }

    public CommandBuildResult Build()
    {
        if (Path != null)
        {
            return new CommandBuildResult.Success(new Connect(Path, FileSystemFactory));
        }

        return new CommandBuildResult.Failure("invalid path");
    }
}
