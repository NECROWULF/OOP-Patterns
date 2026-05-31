using Labwork5.Application.Abstractions.Persistance;
using Labwork5.Application.Abstractions.Persistance.Repositories;

namespace Labwork5.Infrastructure.Persistence.Persistense;

public class PersistenceContext : IPersistenceContext
{
    public PersistenceContext(IAccountRepository accounts, IOperationRepository operations, ISessionRepository sessions, IAdminPasswordRepository adminPasswords)
    {
        Accounts = accounts;
        Operations = operations;
        Sessions = sessions;
        AdminPasswords = adminPasswords;
    }

    public IAccountRepository Accounts { get; }

    public IOperationRepository Operations { get; }

    public ISessionRepository Sessions { get; }

    public IAdminPasswordRepository AdminPasswords { get; }
}
