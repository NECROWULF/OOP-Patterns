using Lab5.Domain.Accounts;

namespace Lab5.Domain.Sessions;

public interface ISession
{
    Guid Id { get; }

    bool CanIteractWithAccount(AccountNumber accountNumber);
}
