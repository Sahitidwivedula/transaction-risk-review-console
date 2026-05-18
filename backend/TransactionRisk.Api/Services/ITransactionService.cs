using TransactionRisk.Api.Dtos;
using TransactionRisk.Api.Models;

namespace TransactionRisk.Api.Services;

public interface ITransactionService
{
    Task<List<TransactionDto>> GetTransactionsAsync(string? search, string? riskLevel, string? status);
    Task<TransactionDto?> GetTransactionByIdAsync(int id);
    Task<TransactionDto?> AddReviewActionAsync(int id, TransactionStatus action, ReviewRequestDto request);
    Task<DashboardSummaryDto> GetDashboardSummaryAsync();
}
