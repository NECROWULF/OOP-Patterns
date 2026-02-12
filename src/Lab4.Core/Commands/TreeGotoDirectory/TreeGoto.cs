namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeGotoDirectory;

public record TreeGoto(Path Path) : ICommand
{
    public void Execute()
    {
        throw new NotImplementedException();
    }
}
