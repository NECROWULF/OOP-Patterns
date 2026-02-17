using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;
using System.Diagnostics;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileRenameDirectory;

public record FileRename(string Path, string Filename) : ICommand
{
    public ExecutionResult Execute(Connection connection)
    {
        if (connection.IsDisconnected())
        {
            return new ExecutionResult.Failure("connection is disconnected");
        }

        bool result = connection.FileSystem?.RenameFile(Path, Filename)
                      ?? throw new UnreachableException();
        return result ?
            new ExecutionResult.Success() :
            new ExecutionResult.Failure("unexpected error");
    }
}
