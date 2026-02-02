namespace Itmo.ObjectOrientedProgramming.Lab4.Core.CommandResolver;

public interface IParserChainPart
{
    ICommand GetCommand(IList<string> args);
}
