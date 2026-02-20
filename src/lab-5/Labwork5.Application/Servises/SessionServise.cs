using Lab5.Domain.Accounts;
using Lab5.Domain.Sessions;
using Labwork.Application.Mapping;
using Labwork5.Application.Abstractions.Persistance;
using Labwork5.Application.Abstractions.Persistance.Queries;
using Labwork5.Application.Contracrs.Sessions;
using Labwork5.Application.Contracrs.Sessions.Operations;
using AccountQuery = Labwork5.Application.Abstractions.Persistance.Queries.AccountQuery;

namespace Labwork.Application.Servises;

public class SessionServise : ISessionServise
{
    private readonly IPersistenceContext _context;

    public SessionServise(IPersistenceContext context)
    {
        _context = context;
    }

    public CreateSession.Response CreateSession(CreateSession.Request request)
    {
        Account? account = _context.Accounts
            .Query(AccountQuery.Build(builder => builder.WithNumber(new AccountNumber(request.AccountNumber))))
            .SingleOrDefault();

        if (account is null)
        {
            return new CreateSession.Response.Failure("Account not found");
        }

        if (account.Pin.Check(new Pin(request.Pin)) is false)
        {
            return new CreateSession.Response.Failure("Pin is invalid");
        }

        var session = new Session(
            Guid.NewGuid(),
            new AccountNumber(request.AccountNumber));

        return new CreateSession.Response.Success(
            _context.Sessions.OpenSession(session).MapToDto());
    }

    public CreateAdminSession.Response CreateAdminSession(CreateAdminSession.Request request)
    {
        var password = new AdminPassword(request.Password);
        if (_context.AdminPasswords.Query(new AdminPasswordQuery(password)) is false)
        {
            return new CreateAdminSession.Response.Failure("Password is invalid");
        }

        var session = new AdminSession(
            Guid.NewGuid());

        return new CreateAdminSession.Response.Success(
            _context.Sessions.OpenSession(session).MapToDto());
    }

    public CreateAdminPassword.Response CreateAdminPassword(CreateAdminPassword.Request request)
    {
        if (!_context.Sessions.Query(new AdminSessionQuery()).Any())
        {
            return new CreateAdminPassword.Response.Failure("no admin session found");
        }

        _context.AdminPasswords.Add(new AdminPassword(request.Password));
        return new CreateAdminPassword.Response.Success();
    }
}
