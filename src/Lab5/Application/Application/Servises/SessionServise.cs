using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Queries;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Application.Mapping;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions.Operations;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Sessions;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Application.Servises;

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
        if (password.CheckPassword() is false)
        {
            return new CreateAdminSession.Response.Failure("Password is invalid");
        }

        var session = new AdminSession(
            Guid.NewGuid());

        return new CreateAdminSession.Response.Success(
            _context.Sessions.OpenSession(session).MapToDto());
    }
}
