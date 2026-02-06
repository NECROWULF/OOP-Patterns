using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Operations.Operations;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Operations;

public interface IOperationServise
{
    ShowOperationHistory.Response ShowOperationHistory(ShowOperationHistory.Request request);
}
