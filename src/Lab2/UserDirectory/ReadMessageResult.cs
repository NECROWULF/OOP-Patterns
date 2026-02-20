namespace Itmo.ObjectOrientedProgramming.Lab2.UserDirectory;

public abstract record ReadMessageResult
{
    private ReadMessageResult() { }

    public sealed record Success : ReadMessageResult;

    public sealed record Failure(string Message) : ReadMessageResult;
}
