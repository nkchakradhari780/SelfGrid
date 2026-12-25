using Backend.BuildingBlocks.Security;
using Backend.Modules.Finance.Application;
using Backend.Modules.Finance.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Finance.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/finance")]
public sealed class FinanceController(IFinanceService financeService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("accounts")]
    public async Task<ActionResult<IReadOnlyList<FinanceAccount>>> ListAccounts(CancellationToken ct) =>
        Ok(await financeService.ListAccountsAsync(currentUser.GetRequiredUserId(), ct));

    [HttpPost("accounts")]
    public async Task<ActionResult<FinanceAccount>> CreateAccount([FromBody] CreateAccountRequest request, CancellationToken ct) =>
        Ok(await financeService.CreateAccountAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPost("transactions")]
    public async Task<ActionResult<FinanceTransaction>> RecordTransaction(
        [FromBody] CreateTransactionRequest request, CancellationToken ct) =>
        Ok(await financeService.RecordTransactionAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPost("transfers")]
    public async Task<IActionResult> Transfer([FromBody] TransferRequest request, CancellationToken ct)
    {
        var (txOut, txIn) = await financeService.TransferAsync(currentUser.GetRequiredUserId(), request, ct);
        return Ok(new { transferOut = txOut, transferIn = txIn });
    }

    [HttpPost("budgets")]
    public async Task<ActionResult<FinanceBudget>> UpsertBudget([FromBody] UpsertBudgetRequest request, CancellationToken ct) =>
        Ok(await financeService.UpsertBudgetAsync(currentUser.GetRequiredUserId(), request, ct));
}
