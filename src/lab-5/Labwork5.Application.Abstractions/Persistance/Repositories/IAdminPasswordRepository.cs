using Lab5.Domain.Sessions;
using Labwork5.Application.Abstractions.Persistance.Queries;

namespace Labwork5.Application.Abstractions.Persistance.Repositories;

public interface IAdminPasswordRepository
{
    AdminPassword Add(AdminPassword adminPassword);

    bool Query(AdminPasswordQuery query);
}
