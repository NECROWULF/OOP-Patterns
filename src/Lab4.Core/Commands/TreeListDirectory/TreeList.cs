using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeListDirectory;

public record TreeList(TreeListDepth Depth) : ICommand
{
    public ExecutionResult Execute(Connection connection)
    {
        if (connection.IsDisconnected())
        {
            return new ExecutionResult.Failure("connection is disconnected");
        }

        connection.FileSystem?.Tree(Depth.Value);

        return new ExecutionResult.Success();
    }
}
