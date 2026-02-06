using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance.Queries;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance.Repositories;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Sessions;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.Persistense.Repositories;

public class SessionRepository : ISessionRepository
{
    private readonly List<ISession> _sessions = [];

    public Session OpenSession(Session session)
    {
        _sessions.Add(session);
        return session;
    }

    public AdminSession OpenSession(AdminSession session)
    {
        _sessions.Add(session);
        return session;
    }

    public IEnumerable<ISession> Query(SessionQuery query)
    {
        return _sessions
            .Where(session => query.SessionIds is [] || query.SessionIds.Contains(session.Id));
    }
}
