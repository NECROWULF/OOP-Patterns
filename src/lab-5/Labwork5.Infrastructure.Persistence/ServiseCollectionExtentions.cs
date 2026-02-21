using Labwork5.Application.Abstractions.Persistance;
using Labwork5.Application.Abstractions.Persistance.Repositories;
using Labwork5.Infrastructure.Persistence.Persistense;
using Labwork5.Infrastructure.Persistence.Persistense.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Labwork5.Infrastructure.Persistence;

public static class ServiseCollectionExtentions
{
    public static IServiceCollection AddInfrastructurePersistence(this IServiceCollection collection)
    {
        collection.AddScoped<IPersistenceContext, PersistenceContext>();

        collection.AddSingleton<IAccountRepository, AccountRepository>();
        collection.AddSingleton<IOperationRepository, OperationRepository>();
        collection.AddSingleton<ISessionRepository, SessionRepository>();
        collection.AddSingleton<IAdminPasswordRepository, AdminPasswordRepository>();

        return collection;
    }
}
