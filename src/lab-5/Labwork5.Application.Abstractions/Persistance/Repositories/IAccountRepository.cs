using Lab5.Domain.Accounts;
using AccountQuery = Labwork5.Application.Abstractions.Persistance.Queries.AccountQuery;

namespace Labwork5.Application.Abstractions.Persistance.Repositories;

public interface IAccountRepository
{
    Account Add(Account account);

    IEnumerable<Account> Query(AccountQuery query);
}
