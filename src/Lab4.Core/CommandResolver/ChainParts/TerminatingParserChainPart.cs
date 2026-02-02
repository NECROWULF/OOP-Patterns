namespace Itmo.ObjectOrientedProgramming.Lab4.Core.CommandResolver.ChainParts;

public class ParserChainPart : IParserChainPart
{
    private readonly IParserChainPart _next;

    public string ExpectedString { get; private set; }

    private readonly int _indexOfCheckingElement;

    private readonly ICommand _command;

    public ParserChainPart(IParserChainPart next, string expectedString, int indexOfCheckingElement, ICommand command)
    {
        _next = next;
        ExpectedString = expectedString;
        _indexOfCheckingElement = indexOfCheckingElement;
        _command = command;
    }

    public ICommand GetCommand(IList<string> args)
    {
        if (args[_indexOfCheckingElement] != ExpectedString)
        {
            return _next.GetCommand(args);
        }

        return _command;
    }
}
