using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileDeleteDirectory;

public record FileDelete(string Path) : ICommand
{
    public ExecutionResult Execute(Connection connection)
    {
        if (connection.IsDisconnected())
        {
            return new ExecutionResult.Failure("The connection is disconnected");
        }

        string? path = connection.GetAbsoluteFilePath(Path);
        if (path == null)
        {
            return new ExecutionResult.Failure("path not found");
        }

        if (connection.ConnectionState?.FileDeleter == null)
        {
            return new ExecutionResult.Failure("resolver not found");
        }

        bool result = connection.ConnectionState.FileDeleter.DeleteFile(path);

        return result ?
            new ExecutionResult.Success() :
            new ExecutionResult.Failure("unexpected error");
    }
}
