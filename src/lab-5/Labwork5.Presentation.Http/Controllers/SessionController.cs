using Labwork5.Application.Contracrs.Sessions;
using Labwork5.Application.Contracrs.Sessions.Models;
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
        CreateSession.Response response = _sessionServise.CreateSession(request);

        return response switch
        {
            CreateSession.Response.Success success => Ok(success.Session),
            CreateSession.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("admin")]
    public ActionResult<SessionDto> AdminSessionCreate(string password)
    {
        var request = new CreateAdminSession.Request(password);
        CreateAdminSession.Response response = _sessionServise.CreateAdminSession(request);

        return response switch
        {
            CreateAdminSession.Response.Failure failure => BadRequest(failure.Message),
            CreateAdminSession.Response.Success success => Ok(success.Session),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("admin-password")]
    public ActionResult AdminPassportCreate(string password)
    {
        var request = new CreateAdminPassword.Request(password);
        CreateAdminPassword.Response response = _sessionServise.CreateAdminPassword(request);
        return response switch
        {
            CreateAdminPassword.Response.Success => Ok(),
            CreateAdminPassword.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }
}
