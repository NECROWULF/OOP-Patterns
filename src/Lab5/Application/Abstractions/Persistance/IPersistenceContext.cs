using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance.Repositories;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance;

public interface IPersistenceContext
{
    IAccountRepository Accounts { get; }

    IOperationRepository Operations { get; }

    ISessionRepository Sessions { get; }
}
