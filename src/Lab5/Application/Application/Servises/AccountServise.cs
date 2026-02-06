using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance.Queries;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Queries;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Application.Mapping;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts.Operations;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Sessions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Application.Servises;

public class AccountServise : IAccountServise
{
    private readonly IPersistenceContext _context;

    public AccountServise(IPersistenceContext context)
    {
        _context = context;
    }

    public CreateAccount.Response CreateAccount(CreateAccount.Request request)
    {
        var account = new Account(
            AccountNumber.Default,
            new Pin(request.Pin));
        account = _context.Accounts.Add(account);

        return new CreateAccount.Response(account.MapToDto());
    }

    public ShowBalance.Response ShowBalance(ShowBalance.Request request)
    {
        Account? account = _context.Accounts
            .Query(AccountQuery.Build(builder => builder.WithNumber(new AccountNumber(request.AccountNumber))))
            .SingleOrDefault();
        if (account is null)
        {
            return new ShowBalance.Response.Failure("Account not found");
        }

        ISession? session = _context.Sessions
            .Query(SessionQuery.Build(builder => builder.WithSessionId(request.SessionId)))
            .FirstOrDefault();

        if (session is null)
        {
            return new ShowBalance.Response.Failure("Session not found");
        }

        if (session.CanIteractWithAccount(account.Number))
        {
            return new ShowBalance.Response.Failure("Session cannot iteract with account");
        }

        return new ShowBalance.Response.Success(account.MapToDto());
    }

    public WithdrawMoney.Response WithdrawMoney(WithdrawMoney.Request request)
    {
        Account? account = _context.Accounts
            .Query(AccountQuery.Build(builder => builder.WithNumber(new AccountNumber(request.AccountNumber))))
            .SingleOrDefault();
        if (account is null)
        {
            return new WithdrawMoney.Response.Failure("Account not found");
        }

        ISession? session = _context.Sessions
            .Query(SessionQuery.Build(builder => builder.WithSessionId(request.SessionId)))
            .FirstOrDefault();

        if (session is null)
        {
            return new WithdrawMoney.Response.Failure("Session not found");
        }

        if (session.CanIteractWithAccount(account.Number))
        {
            return new WithdrawMoney.Response.Failure("Session cannot iteract with account");
        }

        account.WithdrawMoney(new Money(request.Amount));

        return new WithdrawMoney.Response.Success();
    }

    public DepositeMoney.Response DepositeMoney(DepositeMoney.Request request)
    {
        Account? account = _context.Accounts
            .Query(AccountQuery.Build(builder => builder.WithNumber(new AccountNumber(request.AccountNumber))))
            .SingleOrDefault();
        if (account is null)
        {
            return new DepositeMoney.Response.Failure("Account not found");
        }

        account.DepositeMoney(new Money(request.Amount));

        return new DepositeMoney.Response.Success();
    }
}
