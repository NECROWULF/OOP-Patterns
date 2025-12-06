namespace Itmo.ObjectOrientedProgramming.Lab3;

public abstract record AddUnitToTableResult
{
    public sealed record Success : AddUnitToTableResult;

    public sealed record TooLargeTable : AddUnitToTableResult;
}
