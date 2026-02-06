using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance.Repositories;
using Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.Persistense;
using Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.Persistense.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure;

public static class ServiseCollectionExtentions
{
    public static IServiceCollection AddInfraStructurePersistence(this IServiceCollection collection)
    {
        collection.AddScoped<IPersistenceContext, PersistenceContext>();

        collection.AddSingleton<IAccountRepository, AccountRepository>();
        collection.AddSingleton<IOperationRepository, OperationRepository>();
        collection.AddSingleton<ISessionRepository, SessionRepository>();

        return collection;
    }
}
