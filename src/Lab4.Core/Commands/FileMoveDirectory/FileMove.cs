using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileMoveDirectory;

public record FileMove(string SourcePath, string DestinationPath) : ICommand
{
    public ExecutionResult Execute(Connection connection)
    {
        if (connection.IsDisconnected())
        {
            return new ExecutionResult.Failure("connection is disconnected");
        }

        string? sourcePath = connection.GetAbsoluteFilePath(SourcePath);
        string? destinationPath = connection.GetAbsoluteFilePath(DestinationPath);
        if (sourcePath == null || destinationPath == null)
        {
            return new ExecutionResult.Failure("paths not found");
        }

        if (connection.ConnectionState?.FileMover == null)
        {
            return new ExecutionResult.Failure("Resolver not found");
        }

        bool result = connection.ConnectionState.FileMover.MoveFile(sourcePath, destinationPath);
        return result ?
            new ExecutionResult.Success() :
            new ExecutionResult.Failure("unexpected error");
    }
}
