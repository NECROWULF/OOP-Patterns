using Lab5.Domain.Accounts;
using Lab5.Domain.Sessions;
using Labwork.Application.Servises;
using Labwork5.Application.Abstractions.Persistance.Queries;
using Labwork5.Application.Abstractions.Persistance.Repositories;
using Labwork5.Application.Contracrs.Accounts.Operations;
using Labwork5.Infrastructure.Persistence.Persistense;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests;

public class Test
{
    [Fact]
    public void DepositeMoneyTest()
    {
        // arrange
        IAccountRepository accountRepository = Substitute.For<IAccountRepository>();
        ISessionRepository sessionRepository = Substitute.For<ISessionRepository>();
        IOperationRepository operationRepository = Substitute.For<IOperationRepository>();
        IAdminPasswordRepository adminPasswordRepository = Substitute.For<IAdminPasswordRepository>();

        var persistenceContext = new PersistenceContext(
            accountRepository,
            operationRepository,
            sessionRepository,
            adminPasswordRepository);

        var accountService = new AccountServise(persistenceContext);

        var account = new Account(new AccountNumber(0L), new Pin(0));

        accountRepository
            .Query(Arg.Any<AccountQuery>())
            .Returns([account]);

        // act
        accountService.DepositeMoney(new DepositeMoney.Request(account.Number.Number, 100));

        // assert
        accountRepository.Received().Query(Arg.Any<AccountQuery>());
        Assert.Equal(100, account.Balance.Amount);
    }

    [Fact]
    public void WithDrawMuchMoneyTest()
    {
        // arrange
        IAccountRepository accountRepository = Substitute.For<IAccountRepository>();
        ISessionRepository sessionRepository = Substitute.For<ISessionRepository>();
        IOperationRepository operationRepository = Substitute.For<IOperationRepository>();
        IAdminPasswordRepository adminPasswordRepository = Substitute.For<IAdminPasswordRepository>();

        var persistenceContext = new PersistenceContext(
            accountRepository,
            operationRepository,
            sessionRepository,
            adminPasswordRepository);

        var accountService = new AccountServise(persistenceContext);

        var account = new Account(new AccountNumber(0L), new Pin(0));
        var session = new AdminSession(Guid.NewGuid());

        sessionRepository
            .Query(Arg.Any<SessionQuery>())
            .Returns([session]);
        accountRepository
            .Query(Arg.Any<AccountQuery>())
            .Returns([account]);

        // act
        accountService.DepositeMoney(new DepositeMoney.Request(
            account.Number.Number,
            50));
        accountService.WithdrawMoney(new WithdrawMoney.Request(
            session.Id,
            account.Number.Number,
            100));

        // assert
        accountRepository.Received().Query(Arg.Any<AccountQuery>());
        Assert.Equal(50, account.Balance.Amount);
    }

    [Fact]
    public void WithDrawLittleMoneyTest()
    {
        // arrange
        IAccountRepository accountRepository = Substitute.For<IAccountRepository>();
        ISessionRepository sessionRepository = Substitute.For<ISessionRepository>();
        IOperationRepository operationRepository = Substitute.For<IOperationRepository>();
        IAdminPasswordRepository adminPasswordRepository = Substitute.For<IAdminPasswordRepository>();

        var persistenceContext = new PersistenceContext(
            accountRepository,
            operationRepository,
            sessionRepository,
            adminPasswordRepository);

        var accountService = new AccountServise(persistenceContext);

        var account = new Account(new AccountNumber(0L), new Pin(0));
        var session = new AdminSession(Guid.NewGuid());

        sessionRepository
            .Query(Arg.Any<SessionQuery>())
            .Returns([session]);
        accountRepository
            .Query(Arg.Any<AccountQuery>())
            .Returns([account]);

        // act
        accountService.DepositeMoney(new DepositeMoney.Request(
            account.Number.Number,
            125));

        accountService.WithdrawMoney(new WithdrawMoney.Request(session.Id, account.Number.Number, 100));

        // assert
        accountRepository.Received().Query(Arg.Any<AccountQuery>());

        Assert.Equal(25, account.Balance.Amount);
    }
}
