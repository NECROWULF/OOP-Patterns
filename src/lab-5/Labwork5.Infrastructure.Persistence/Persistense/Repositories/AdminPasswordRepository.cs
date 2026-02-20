using Lab5.Domain.Sessions;
using Labwork5.Application.Abstractions.Persistance.Queries;
using Labwork5.Application.Abstractions.Persistance.Repositories;

namespace Labwork5.Infrastructure.Persistence.Persistense.Repositories;

public class AdminPasswordRepository : IAdminPasswordRepository
{
    private readonly HashSet<AdminPassword> _passwords = [new AdminPassword("password")];

    public AdminPassword Add(AdminPassword adminPassword)
    {
        _passwords.Add(adminPassword);
        return adminPassword;
    }

    public bool Query(AdminPasswordQuery query)
    {
        return _passwords.Contains(query.Password);
    }
}
