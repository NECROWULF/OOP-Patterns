using Labwork5.Application.Abstractions.Persistance.Repositories;

namespace Labwork5.Application.Abstractions.Persistance;

public interface IPersistenceContext
{
    IAccountRepository Accounts { get; }

    IOperationRepository Operations { get; }

    ISessionRepository Sessions { get; }

    IAdminPasswordRepository AdminPasswords { get; }
}
