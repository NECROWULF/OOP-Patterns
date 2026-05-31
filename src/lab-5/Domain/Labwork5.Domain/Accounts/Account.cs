using Lab5.Domain.ValueObjects;

namespace Lab5.Domain.Accounts;

public record Account(AccountNumber Number, Pin Pin)
{
    public Money Balance { get; private set; } = new Money(0);

    public WithdrawMoneyResult WithdrawMoney(Money withdrawing)
    {
        if (withdrawing.Amount > Balance.Amount)
        {
            return new WithdrawMoneyResult.LackOfMoney();
        }

        Balance -= withdrawing;
        return new WithdrawMoneyResult.Success();
    }

    public void DepositeMoney(Money amount)
    {
        Balance += amount;
    }
}
