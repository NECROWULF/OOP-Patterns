using Lab5.Domain.Sessions;
using Labwork5.Application.Abstractions.Persistance.Queries;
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

    public IEnumerable<AdminSession> Query(AdminSessionQuery query)
    {
        foreach (ISession session in _sessions)
        {
            if (session is AdminSession adminSession)
            {
                yield return adminSession;
            }
        }
    }
}
