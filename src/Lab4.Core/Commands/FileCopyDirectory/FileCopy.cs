using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers;
using System.Diagnostics;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCopyDirectory;

public record FileCopy(string SourcePath, string DestinationPath) : ICommand
{
    public ExecutionResult Execute(Connection connection)
    {
        if (connection.IsDisconnected())
        {
            return new ExecutionResult.Failure("The connection is disconnected");
        }

        ResolveResult result = connection.FileSystem?.CopyFile(SourcePath, DestinationPath)
                      ?? throw new UnreachableException();

        return result is ResolveResult.Failure failure ?
            new ExecutionResult.Failure(failure.Message)
            : new ExecutionResult.Success();
    }
}
