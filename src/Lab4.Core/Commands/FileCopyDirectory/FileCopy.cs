using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCopyDirectory;

public record FileCopy(string SourcePath, string DestinationPath) : ICommand
{
    public ExecutionResult Execute(Connection connection)
    {
        if (connection.IsDisconnected())
        {
            return new ExecutionResult.Failure("The connection is disconnected");
        }

        string? soursePath = connection.GetAbsoluteFilePath(SourcePath);
        string? destinationPath = connection.GetAbsoluteFilePath(DestinationPath, false);

        if (soursePath == null || destinationPath == null)
        {
            return new ExecutionResult.Failure("invalid paths");
        }

        if (connection.FileCopier == null)
        {
            return new ExecutionResult.Failure("Resolver not found");
        }

        bool result = connection.FileCopier.CopyFile(soursePath, destinationPath);

        return result ?
            new ExecutionResult.Success() :
            new ExecutionResult.Failure("unexpected error");
    }
}
