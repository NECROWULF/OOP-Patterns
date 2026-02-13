using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory;

public record LocalConnect : Connect
{
    public LocalConnect(string path) : base(path)
    {
    }

    public override ExecutionResult Execute(Connection connection)
    {
        return connection.LocalConnect(Path)
            ? new ExecutionResult.Success()
            : new ExecutionResult.Failure("directory not found");
    }
}
