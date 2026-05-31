using Labwork5.Application.Contracrs.Accounts.Operations;

namespace Labwork5.Application.Contracrs.Accounts;

public interface IAccountServise
{
    CreateAccount.Response CreateAccount(CreateAccount.Request request);

    ShowBalance.Response ShowBalance(ShowBalance.Request request);

    WithdrawMoney.Response WithdrawMoney(WithdrawMoney.Request request);

    DepositeMoney.Response DepositeMoney(DepositeMoney.Request request);
}
