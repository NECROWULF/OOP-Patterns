using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory;

public record Connect(string Path, IFileSystemFactory FileSystemFactory) : ICommand
{
    public ExecutionResult Execute(Connection connection)
    {
        connection.Connect(FileSystemFactory.Create(Path));
        return new ExecutionResult.Success();
    }
}
