using Labwork5.Application.Contracrs.Accounts;
using Labwork5.Application.Contracrs.Accounts.Models;
using Labwork5.Application.Contracrs.Accounts.Operations;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Labwork5.Presentation.Http.Controllers;

[ApiController]
[Route("/api/account")]
public class AccountController : ControllerBase
{
    private readonly IAccountServise _accountServise;

    public AccountController(IAccountServise accountServise)
    {
        _accountServise = accountServise;
    }

    [HttpPost("create")]
    public ActionResult<AccountDto> AccountCreate(int pin)
    {
        var request = new CreateAccount.Request(pin);
        CreateAccount.Response responce = _accountServise.CreateAccount(request);

        return Ok(responce);
    }

    [HttpPost("show")]
    public ActionResult<AccountDto> BalanceShow(Guid sessionId, long accountNumber, int pin)
    {
        var request = new ShowBalance.Request(sessionId, accountNumber);
        ShowBalance.Response responce = _accountServise.ShowBalance(request);
        return responce switch
        {
            ShowBalance.Response.Success success => Ok(success.Account),
            ShowBalance.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("withdraw")]
    public ActionResult<AccountDto> MoneyWithdraw(Guid sessionId, long accountNumber, decimal amount)
    {
        var request = new WithdrawMoney.Request(sessionId, accountNumber, amount);
        WithdrawMoney.Response responce = _accountServise.WithdrawMoney(request);
        return responce switch
        {
            WithdrawMoney.Response.Success success => Ok(success),
            WithdrawMoney.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("deposite")]
    public ActionResult<AccountDto> MoneyDeposite(Guid sessionId, long accountNumber, decimal amount)
    {
        var request = new DepositeMoney.Request(accountNumber, amount);
        DepositeMoney.Response responce = _accountServise.DepositeMoney(request);

        return responce switch
        {
            DepositeMoney.Response.Success success => Ok(success),
            DepositeMoney.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }
}
