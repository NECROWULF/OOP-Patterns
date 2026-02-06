using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance.Queries;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Operations;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance.Repositories;

public interface IOperationRepository
{
    Operation Add(Operation operation);

    IEnumerable<Operation> Query(OperationQuery query);
}
