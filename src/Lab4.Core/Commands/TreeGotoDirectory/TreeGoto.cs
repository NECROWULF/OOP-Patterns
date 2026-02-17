using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers;
using System.Diagnostics;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeGotoDirectory;

public record TreeGoto(string Path) : ICommand
{
    public ExecutionResult Execute(Connection connection)
    {
        if (connection.IsDisconnected())
        {
            return new ExecutionResult.Failure("connection is disconnected");
        }

        ResolveResult result = connection.FileSystem?.SetCurrentPath(Path)
            ?? throw new UnreachableException();

        return result is ResolveResult.Failure failure ?
            new ExecutionResult.Failure(failure.Message)
            : new ExecutionResult.Success();
    }
}
