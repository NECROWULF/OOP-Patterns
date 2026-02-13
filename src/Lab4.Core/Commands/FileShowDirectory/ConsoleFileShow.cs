using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory;

public record ConsoleFileShow(string Path) : FileShow(Path)
{
    public override ExecutionResult Execute(Connection connection)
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

        if (connection.FileShower == null)
        {
            return new ExecutionResult.Failure("resolver not found");
        }

        bool result = connection.FileShower.ShowFile(path, Console.Out);
        return result ?
            new ExecutionResult.Success() :
            new ExecutionResult.Failure("unexpected error");
    }
}
