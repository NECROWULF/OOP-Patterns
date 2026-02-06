using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Accounts;

public record Account(AccountNumber Number, Pin Pin)
{
    public Money Balance { get; private set; } = new Money(0);

    public void WithdrawMoney(Money withdrawing)
    {
        if (withdrawing.Amount > Balance.Amount)
        {
            throw new Exception("Not enough money");
        }

        Balance -= withdrawing;
    }

    public void DepositeMoney(Money amount)
    {
        Balance += amount;
    }
}
