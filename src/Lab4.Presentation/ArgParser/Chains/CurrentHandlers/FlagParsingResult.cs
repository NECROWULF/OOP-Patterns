namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers;

public abstract record FlagParsingResult
{
    public record Success : FlagParsingResult;

    public record Failure(string Message) : FlagParsingResult;
}
