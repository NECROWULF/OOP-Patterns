using Lab5.Domain.Accounts;
using Lab5.Domain.Sessions;
using Lab5.Domain.ValueObjects;
using Labwork.Application.Mapping;
using Labwork5.Application.Abstractions.Persistance;
using Labwork5.Application.Contracrs.Accounts;
using Labwork5.Application.Contracrs.Accounts.Operations;
using System.Diagnostics;
using AccountQuery = Labwork5.Application.Abstractions.Persistance.Queries.AccountQuery;
using SessionQuery = Labwork5.Application.Abstractions.Persistance.Queries.SessionQuery;

namespace Labwork.Application.Servises;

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

        if (session.CanIteractWithAccount(account.Number) is false)
        {
            return new WithdrawMoney.Response.Failure("Session cannot interact with account");
        }

        WithdrawMoneyResult result = account.WithdrawMoney(new Money(request.Amount));

        return result switch
        {
            WithdrawMoneyResult.LackOfMoney lackOfMoney => new WithdrawMoney.Response.Failure("lack of money"),
            WithdrawMoneyResult.Success success => new WithdrawMoney.Response.Success(),
            _ => throw new UnreachableException(),
        };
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
