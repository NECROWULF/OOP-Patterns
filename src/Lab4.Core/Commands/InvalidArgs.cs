namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public record InvalidArgs : ICommand
{
    public void Execute()
    {
        Console.WriteLine("Invalid args");
    }
}
