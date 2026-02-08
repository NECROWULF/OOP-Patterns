using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions;
using Labwork.Application.Servises;
using Labwork5.Application.Contracrs.Accounts;
using Labwork5.Application.Contracrs.Operations;
using Microsoft.Extensions.DependencyInjection;

namespace Labwork.Application;

public static class ServiseCollectionExtentions
{
    public static IServiceCollection AddApplication(this IServiceCollection collection)
    {
        collection.AddScoped<IAccountServise, AccountServise>();
        collection.AddScoped<IOperationServise, OperationServise>();
        collection.AddScoped<ISessionServise, SessionServise>();

        return collection;
    }
}
