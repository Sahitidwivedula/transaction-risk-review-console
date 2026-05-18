using Microsoft.AspNetCore.Mvc;
using TransactionRisk.Api.Dtos;
using TransactionRisk.Api.Models;
using TransactionRisk.Api.Services;

namespace TransactionRisk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;
    private readonly IAiRiskSummaryService _aiRiskSummaryService;

    public TransactionsController(ITransactionService transactionService, IAiRiskSummaryService aiRiskSummaryService)
    {
        _transactionService = transactionService;
        _aiRiskSummaryService = aiRiskSummaryService;
    }

    [HttpGet]
    public async Task<ActionResult<List<TransactionDto>>> GetTransactions([FromQuery] string? search, [FromQuery] string? riskLevel, [FromQuery] string? status)
    {
        return Ok(await _transactionService.GetTransactionsAsync(search, riskLevel, status));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TransactionDto>> GetTransaction(int id)
    {
        var transaction = await _transactionService.GetTransactionByIdAsync(id);
        return transaction is null ? NotFound() : Ok(transaction);
    }

    [HttpPost("{id:int}/approve")]
    public async Task<ActionResult<TransactionDto>> Approve(int id, ReviewRequestDto request)
    {
        var transaction = await _transactionService.AddReviewActionAsync(id, TransactionStatus.Approved, request);
        return transaction is null ? NotFound() : Ok(transaction);
    }

    [HttpPost("{id:int}/escalate")]
    public async Task<ActionResult<TransactionDto>> Escalate(int id, ReviewRequestDto request)
    {
        var transaction = await _transactionService.AddReviewActionAsync(id, TransactionStatus.Escalated, request);
        return transaction is null ? NotFound() : Ok(transaction);
    }

    [HttpPost("{id:int}/reject")]
    public async Task<ActionResult<TransactionDto>> Reject(int id, ReviewRequestDto request)
    {
        var transaction = await _transactionService.AddReviewActionAsync(id, TransactionStatus.Rejected, request);
        return transaction is null ? NotFound() : Ok(transaction);
    }

    [HttpPost("{id:int}/ai-risk-summary")]
    public async Task<ActionResult<AiRiskSummaryResponseDto>> GenerateAiRiskSummary(int id)
    {
        var result = await _aiRiskSummaryService.GenerateSummaryAsync(id);
        return result is null ? NotFound() : Ok(result);
    }
}
