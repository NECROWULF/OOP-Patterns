namespace Itmo.ObjectOrientedProgramming.Lab4.Core.CommandResolver.Commands;

public class InvalidArgs : ICommand
{
    public void Resolve()
    {
        // TODO
    }

    public class Builder : ICommandBuilder
    {
        public ICommand Build()
        {
            return new InvalidArgs();
        }
    }
}
