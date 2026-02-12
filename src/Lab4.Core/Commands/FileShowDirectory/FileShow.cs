namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory;

public abstract record FileShow(Path Path) : ICommand
{
    public abstract void Execute();
}
