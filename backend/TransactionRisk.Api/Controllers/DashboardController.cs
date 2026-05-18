using Microsoft.AspNetCore.Mvc;
using TransactionRisk.Api.Dtos;
using TransactionRisk.Api.Services;

namespace TransactionRisk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly ITransactionService _transactionService;

    public DashboardController(ITransactionService transactionService) => _transactionService = transactionService;

    [HttpGet("summary")]
    public async Task<ActionResult<DashboardSummaryDto>> GetSummary()
    {
        return Ok(await _transactionService.GetDashboardSummaryAsync());
    }
}
