using Lab5.Domain.Accounts;
using Labwork5.Application.Abstractions.Persistance.Repositories;
using AccountQuery = Labwork5.Application.Abstractions.Persistance.Queries.AccountQuery;

namespace Labwork5.Infrastructure.Persistence.Persistense.Repositories;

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
