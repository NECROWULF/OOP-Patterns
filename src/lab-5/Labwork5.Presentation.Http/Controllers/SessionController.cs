using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions.Models;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions.Operations;
using Labwork5.Application.Contracrs.Sessions;
using Labwork5.Application.Contracrs.Sessions.Operations;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Labwork5.Presentation.Http.Controllers;

[ApiController]
[Route("api/session")]
public class SessionController : ControllerBase
{
    private readonly ISessionServise _sessionServise;

    public SessionController(ISessionServise sessionServise)
    {
        _sessionServise = sessionServise;
    }

    [HttpPost("user")]
    public ActionResult<SessionDto> SessionCreate(long accountNumber, int pin)
    {
        var request = new CreateSession.Request(accountNumber, pin);
        var response = _sessionServise.CreateSession(request);

        return response switch {
            CreateSession.Response.Success success => Ok(success.Session),
            CreateSession.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("admin")]
    public ActionResult<SessionDto> AdminSessionCreate(string password)
    {
        var request = new CreateAdminSession.Request(password);
        var response = _sessionServise.CreateAdminSession(request);

        return response switch {
            CreateAdminSession.Response.Failure failure => BadRequest(failure.Message),
            CreateAdminSession.Response.Success success => Ok(success.Session),
            _ => throw new UnreachableException(),
        };
    }
}
