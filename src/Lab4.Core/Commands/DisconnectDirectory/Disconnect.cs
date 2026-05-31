using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.DisconnectDirectory;

public record Disconnect : ICommand
{
    public ExecutionResult Execute(Connection connection)
    {
        connection.Disconnect();
        return new ExecutionResult.Success();
    }
}
