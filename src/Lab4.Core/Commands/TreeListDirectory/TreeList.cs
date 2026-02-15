using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeListDirectory.Visitors;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;
using System.Diagnostics;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeListDirectory;

public record TreeList(TreeListDepth Depth) : ICommand
{
    public ExecutionResult Execute(Connection connection)
    {
        if (connection.IsDisconnected())
        {
            return new ExecutionResult.Failure("connection is disconnected");
        }

        TreeListVisitor visitor = new TreeListVisitorBuilder()
            .WithDepth(Depth.Value)
            .Build();
        string path = Path.Combine(
            connection.ConnectionState?.ConnectionPath ?? throw new UnreachableException(),
            connection.ConnectionState.CurrentPath ?? throw new UnreachableException());
        visitor.Visit(new DirectoryFileSystemComponent(path));
        return new ExecutionResult.Success();
    }
}
