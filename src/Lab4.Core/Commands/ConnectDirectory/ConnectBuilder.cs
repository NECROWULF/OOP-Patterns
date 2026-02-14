using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory.ConnectFactories;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory;

public class ConnectBuilder
{
    public string? Path { get; private set; }

    public IConnectFactory ConnectFactory { get; private set; } = new LocalConnectFactory();

    public ConnectBuilder WithPath(string path)
    {
        Path = path;
        return this;
    }

    public ConnectBuilder WithMode(IConnectFactory factory)
    {
        ConnectFactory = factory;
        return this;
    }

    public CommandBuildResult Build()
    {
        if (Path != null)
        {
            return new CommandBuildResult.Success(ConnectFactory.CreateConnect(Path));
        }

        return new CommandBuildResult.Failure("invalid path");
    }
}
