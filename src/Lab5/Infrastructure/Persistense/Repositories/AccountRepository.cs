using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance.Repositories;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Queries;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Accounts;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.Persistense.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly Dictionary<AccountNumber, Account> _accounts = [];

    public Account Add(Account account)
    {
        account = new Account(new AccountNumber(_accounts.Count + 1), account.Pin);
        _accounts.Add(account.Number, account);
        return account;
    }

    public IEnumerable<Account> Query(AccountQuery query)
    {
        return _accounts.Values
            .Where(account => query.Numbers is [] || query.Numbers.Contains(account.Number));
    }
}
