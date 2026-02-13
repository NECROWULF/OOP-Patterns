using System.Diagnostics;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory;

public class ConnectBuilder
{
    public string? Path { get; private set; }

    public ConnectMode Mode { get; private set; } = ConnectMode.Local;

    public ConnectBuilder WithPath(string path)
    {
        Path = path;
        return this;
    }

    public ConnectBuilder WithMode(ConnectMode mode)
    {
        Mode = mode;
        return this;
    }

    public CommandBuildResult Build()
    {
        if (Path != null)
        {
            return Mode switch
            {
                ConnectMode.Local => new CommandBuildResult.Success(new LocalConnect(Path)),
                _ => throw new UnreachableException(),
            };
        }

        return new CommandBuildResult.Failure("invalid path");
    }
}
