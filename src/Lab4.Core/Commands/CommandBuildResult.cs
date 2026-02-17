namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public abstract record CommandBuildResult
{
    private CommandBuildResult() { }

    public record Success(ICommand Command) : CommandBuildResult;

    public record Failure(string Message) : CommandBuildResult;
}
