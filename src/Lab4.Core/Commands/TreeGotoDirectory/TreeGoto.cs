using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;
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

        string oldPath = connection.CurrentPath ?? throw new UnreachableException();

        string? path = connection.GetAbsoluteDirectoryPath(Path);
        if (path == null)
        {
            return new ExecutionResult.Failure("file not found");
        }

        connection.CurrentPath = path;

        if (System.IO.Path.GetRelativePath(
                connection.ConnectionPath ?? throw new UnreachableException(),
                path)
            .StartsWith(".."))
        {
            connection.CurrentPath = oldPath;
            return new ExecutionResult.Failure("new path is not a subcategory of connection directory");
        }

        return new ExecutionResult.Success();
    }
}
