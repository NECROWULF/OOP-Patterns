using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory;

public abstract record Connect : ICommand
{
    protected Connect(string path)
    {
        Path = path;
    }

    public string Path { get; private set; }

    public abstract ExecutionResult Execute(Connection connection);
}
