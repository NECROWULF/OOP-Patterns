using Itmo.ObjectOrientedProgramming.Lab5.Domain.Accounts;

namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Sessions;

public record AdminSession(Guid Id) : ISession
{
    public bool CanIteractWithAccount(AccountNumber accountNumber)
    {
        return true;
    }
}
