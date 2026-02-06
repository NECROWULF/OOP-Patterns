namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Operations;

public readonly record struct OperationId(long Id)
{
    public static readonly OperationId Default = new(default);
}
