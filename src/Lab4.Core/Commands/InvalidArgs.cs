using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public record InvalidArgs : ICommand
{
    public ExecutionResult Execute(Connection connection)
    {
        return new ExecutionResult.Failure("invalid args");
    }
}
