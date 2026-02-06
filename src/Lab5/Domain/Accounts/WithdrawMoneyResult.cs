namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Accounts;

public abstract record WithdrawMoneyResult
{
    public record Success : WithdrawMoneyResult;

    public record LackOfMoney : WithdrawMoneyResult;
}
