using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileRenameDirectory;

public record FileRename(string Path, string Filename) : ICommand
{
    public ExecutionResult Execute(Connection connection)
    {
        if (connection.IsDisconnected())
        {
            return new ExecutionResult.Failure("connection is disconnected");
        }

        string? path = connection.GetAbsoluteFilePath(Path);
        if (path == null)
        {
            return new ExecutionResult.Failure("file not found");
        }

        if (connection.ConnectionState?.FileRenamer == null)
        {
            return new ExecutionResult.Failure("resolver not found");
        }

        bool result = connection.ConnectionState.FileRenamer.RenameFile(path, Filename);
        return result ?
            new ExecutionResult.Success() :
            new ExecutionResult.Failure("unexpected error");
    }
}
