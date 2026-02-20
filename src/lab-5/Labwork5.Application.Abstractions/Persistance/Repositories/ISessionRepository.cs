using Lab5.Domain.Sessions;
using Labwork5.Application.Abstractions.Persistance.Queries;
using SessionQuery = Labwork5.Application.Abstractions.Persistance.Queries.SessionQuery;

namespace Labwork5.Application.Abstractions.Persistance.Repositories;

public interface ISessionRepository
{
    Session OpenSession(Session session);

    AdminSession OpenSession(AdminSession session);

    IEnumerable<ISession> Query(SessionQuery query);

    IEnumerable<AdminSession> Query(AdminSessionQuery query);
}
