using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers;
using System.Diagnostics;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileMoveDirectory;

public record FileMove(string SourcePath, string DestinationPath) : ICommand
{
    public ExecutionResult Execute(Connection connection)
    {
        if (connection.IsDisconnected())
        {
            return new ExecutionResult.Failure("connection is disconnected");
        }

        ResolveResult result = connection.FileSystem?.MoveFile(SourcePath, DestinationPath)
            ?? throw new UnreachableException();

        return result is ResolveResult.Failure failure ?
            new ExecutionResult.Failure(failure.Message)
            : new ExecutionResult.Success();
    }
}
