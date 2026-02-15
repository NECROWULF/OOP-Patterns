using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.ConnectionStates;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory;

public record LocalConnect : Connect
{
    public LocalConnect(string path) : base(path)
    {
    }

    public override ExecutionResult Execute(Connection connection)
    {
        return connection.Connect(LocalConnectionState.Create(Path))
            ? new ExecutionResult.Success()
            : new ExecutionResult.Failure("directory not found");
    }
}
