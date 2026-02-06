namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Accounts;

public readonly record struct AccountNumber(long Number)
{
    public static readonly AccountNumber Default = new(default);
}
