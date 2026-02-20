using Labwork5.Application.Contracrs.Sessions.Operations;

namespace Labwork5.Application.Contracrs.Sessions;

public interface ISessionServise
{
    CreateSession.Response CreateSession(CreateSession.Request request);

    CreateAdminSession.Response CreateAdminSession(CreateAdminSession.Request request);

    CreateAdminPassword.Response CreateAdminPassword(CreateAdminPassword.Request request);
}
