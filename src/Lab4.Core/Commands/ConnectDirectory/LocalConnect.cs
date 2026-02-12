namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory;

public record LocalConnect : Connect
{
    public LocalConnect(Path path) : base(path)
    {
    }

    public override void Execute()
    {
        throw new NotImplementedException();
    }
}
