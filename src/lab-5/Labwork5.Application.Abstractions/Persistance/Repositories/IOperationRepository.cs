using Lab5.Domain.Operations;
using OperationQuery = Labwork5.Application.Abstractions.Persistance.Queries.OperationQuery;

namespace Labwork5.Application.Abstractions.Persistance.Repositories;

public interface IOperationRepository
{
    Operation Add(Operation operation);

    IEnumerable<Operation> Query(OperationQuery query);
}
