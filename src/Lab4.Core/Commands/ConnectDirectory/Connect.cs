namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory;

public abstract record Connect : ICommand
{
    protected Connect(Path path)
    {
        Path = path;
    }

    public Path Path { get; private set; }

    public abstract void Execute();
}
