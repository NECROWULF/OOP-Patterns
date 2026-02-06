using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance.Repositories;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.Persistense;

public class PersistenceContext : IPersistenceContext
{
    public PersistenceContext(IAccountRepository accounts, IOperationRepository operations, ISessionRepository sessions)
    {
        Accounts = accounts;
        Operations = operations;
        Sessions = sessions;
    }

    public IAccountRepository Accounts { get; }

    public IOperationRepository Operations { get; }

    public ISessionRepository Sessions { get; }
}
