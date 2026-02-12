namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeListDirectory;

public record TreeList(TreeListDepth Depth) : ICommand
{
    public void Execute()
    {
        throw new NotImplementedException();
    }
}
