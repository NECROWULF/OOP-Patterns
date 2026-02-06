using Itmo.ObjectOrientedProgramming.Lab5.Application.Application.Servises;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Operations;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions;
using Microsoft.Extensions.DependencyInjection;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Application;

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
