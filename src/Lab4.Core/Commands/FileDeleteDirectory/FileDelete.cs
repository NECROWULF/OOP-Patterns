using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;
using System.Diagnostics;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileDeleteDirectory;

public record FileDelete(string Path) : ICommand
{
    public ExecutionResult Execute(Connection connection)
    {
        if (connection.IsDisconnected())
        {
            return new ExecutionResult.Failure("The connection is disconnected");
        }

        bool result = connection.FileSystem?.DeleteFile(Path) ??
                      throw new UnreachableException();

        return result ?
            new ExecutionResult.Success() :
            new ExecutionResult.Failure("unexpected error");
    }
}
