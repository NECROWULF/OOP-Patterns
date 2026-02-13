using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions.Operations;
using Labwork5.Application.Contracrs.Sessions.Operations;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions;

public interface ISessionServise
{
    CreateSession.Response CreateSession(CreateSession.Request request);

    CreateAdminSession.Response CreateAdminSession(CreateAdminSession.Request request);
}
