using LedgerLite.Application.Accounts;
using Microsoft.AspNetCore.Mvc;

namespace LedgerLite.Api.Controllers;

[ApiController]
[Route("api/transfers")]
public class TransfersController(TransferService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(TransferRequest request, CancellationToken ct)
    {
        await service.TransferAsync(request.FromAccountId, request.ToAccountId, request.Amount, ct);
        return NoContent();   // 204: done, nothing to send back
    }
}