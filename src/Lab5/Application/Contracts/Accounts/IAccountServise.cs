using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts.Operations;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts;

public interface IAccountServise
{
    CreateAccount.Response CreateAccount(CreateAccount.Request request);

    ShowBalance.Response ShowBalance(ShowBalance.Request request);

    WithdrawMoney.Response WithdrawMoney(WithdrawMoney.Request request);

    DepositeMoney.Response DepositeMoney(DepositeMoney.Request request);
}
