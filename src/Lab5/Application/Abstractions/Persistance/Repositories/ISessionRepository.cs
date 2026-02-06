using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance.Queries;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Sessions;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance.Repositories;

public interface ISessionRepository
{
    Session OpenSession(Session session);

    AdminSession OpenSession(AdminSession session);

    IEnumerable<ISession> Query(SessionQuery query);
}
