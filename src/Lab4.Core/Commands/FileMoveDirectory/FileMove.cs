using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;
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

        bool result = connection.FileSystem?.MoveFile(SourcePath, DestinationPath)
            ?? throw new UnreachableException();
        return result ?
            new ExecutionResult.Success() :
            new ExecutionResult.Failure("unexpected error");
    }
}
