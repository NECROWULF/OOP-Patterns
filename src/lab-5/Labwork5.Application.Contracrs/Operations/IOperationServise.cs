using Labwork5.Application.Contracrs.Operations.Operations;

namespace Labwork5.Application.Contracrs.Operations;

public interface IOperationServise
{
    ShowOperationHistory.Response ShowOperationHistory(ShowOperationHistory.Request request);
}
