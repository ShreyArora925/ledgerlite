using LedgerLite.Application.Accounts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace LedgerLite.Api.Controllers;

[ApiController]
[Route("api/accounts")]
public class AccountsController(AccountService service) : ControllerBase
{
    // GET api/accounts?page=1&pageSize=20
    [HttpGet]
    public async Task<ActionResult<PagedResponse<AccountResponse>>> List(
        CancellationToken ct, int page = 1, int pageSize = 20)
        => Ok(await service.ListAsync(page, pageSize, ct));

    // GET api/accounts/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AccountDetailsResponse>> GetById(int id, CancellationToken ct)
        => Ok(await service.GetAsync(id, ct));

    // POST api/accounts
    [HttpPost]
    public async Task<ActionResult<AccountResponse>> Open(OpenAccountRequest request, CancellationToken ct)
    {
        var account = await service.OpenAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = account.AccountId }, account);
    }

    // TODO 1: GetTransactions   GET  api/accounts/5/transactions?page=1&pageSize=20
    [HttpGet("{id:int}/transactions")]
    public async Task<ActionResult<PagedResponse<TransactionResponse>>> GetTransactions(
        int id, CancellationToken ct, int page = 1, int pageSize = 20)
        => Ok(await service.GetTransactionsAsync(id, page, pageSize, ct));

    // TODO 2: Deposit           POST api/accounts/5/deposits      body: { "amount": 100 }
    [HttpPost("{id:int}/deposits")]
    public async Task<ActionResult> Deposit(int id, MoneyRequest request, CancellationToken ct)
        => Ok(await service.DepositAsync(id, request.Amount, ct));
    

    // TODO 3: Withdraw          POST api/accounts/5/withdrawals   body: { "amount": 100 }
    [HttpPost("{id:int}/withdrawals")]
    public async Task<ActionResult> Withdraw(int id, MoneyRequest request, CancellationToken ct)
        => Ok(await service.WithdrawAsync(id, request.Amount, ct));
    
}