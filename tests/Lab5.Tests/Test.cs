using Itmo.ObjectOrientedProgramming.Lab5.Domain.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests;

public class Test
{
    [Fact]
    public void Tests()
    {
        var account = new Account(AccountNumber.Default, new Pin(0000));
        account.DepositeMoney(new Money(10000000000));
        Assert.Equal(10000000000, account.Balance.Amount);
        account.WithdrawMoney(new Money(10000000000));
        Assert.Equal(0, account.Balance.Amount);
        try
        {
            account.WithdrawMoney(new Money(10000000000));
            Assert.Fail();
        }
        catch (Exception)
        {
            // ignored
        }
    }
}
