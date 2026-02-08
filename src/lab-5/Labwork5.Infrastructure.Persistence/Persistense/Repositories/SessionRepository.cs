using Lab5.Domain.Sessions;
using Labwork5.Application.Abstractions.Persistance.Repositories;
using SessionQuery = Labwork5.Application.Abstractions.Persistance.Queries.SessionQuery;

namespace Labwork5.Infrastructure.Persistence.Persistense.Repositories;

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
