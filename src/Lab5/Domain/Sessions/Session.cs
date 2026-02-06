using Itmo.ObjectOrientedProgramming.Lab5.Domain.Accounts;

namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Sessions;

public record Session(Guid Id, AccountNumber AccountNumber) : ISession
{
    public bool CanIteractWithAccount(AccountNumber accountNumber)
    {
        return accountNumber == AccountNumber;
    }
}
