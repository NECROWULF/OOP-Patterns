using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory;

public abstract record FileShow(string Path) : ICommand
{
    public abstract ExecutionResult Execute(Connection connection);
}
