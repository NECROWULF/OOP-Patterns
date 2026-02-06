using Itmo.ObjectOrientedProgramming.Lab5.Domain.Accounts;

namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Sessions;

public interface ISession
{
    Guid Id { get; }

    bool CanIteractWithAccount(AccountNumber accountNumber);
}
