namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;

public record Money
{
    public Money(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Money cannot be negative");
        }

        Amount = amount;
    }

    public decimal Amount { get; init; }

    public static Money operator -(Money rhs, Money lhs) => new(rhs.Amount - lhs.Amount);

    public static Money operator +(Money rhs, Money lhs) => new(rhs.Amount + lhs.Amount);
}
