using Labwork5.Application.Contracrs.Operations;
using Labwork5.Application.Contracrs.Operations.Models;
using Labwork5.Application.Contracrs.Operations.Operations;
using Microsoft.AspNetCore.Mvc;

namespace Labwork5.Presentation.Http.Controllers;

[ApiController]
[Route("api/operation")]
public class OperationController : ControllerBase
{
    private readonly IOperationServise _operationServise;

    public OperationController(IOperationServise operationServise)
    {
        _operationServise = operationServise;
    }

    [HttpPost("history")]
    public ActionResult<OperationHistoryDto> OperationHistoryShow(long accountId)
    {
        var request = new ShowOperationHistory.Request(accountId);

        return Ok(_operationServise.ShowOperationHistory(request));
    }
}
