using Itmo.ObjectOrientedProgramming.Lab4.Core.Connections;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeListDirectory;

public record TreeList(TreeListDepth Depth) : ICommand
{
    public ExecutionResult Execute(Connection connection)
    {
        throw new NotImplementedException();
    }
}
