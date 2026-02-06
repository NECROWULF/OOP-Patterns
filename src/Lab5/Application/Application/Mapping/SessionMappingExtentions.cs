using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions.Models;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Sessions;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Application.Mapping;

public static class SessionMappingExtentions
{
    public static SessionDto MapToDto(this Session session)
    {
        return new SessionDto(session.Id, session.AccountNumber.Number);
    }

    public static AdminSessionDto MapToDto(this AdminSession session)
    {
        return new AdminSessionDto(session.Id);
    }
}
