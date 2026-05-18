using TransactionRisk.Api.Dtos;

namespace TransactionRisk.Api.Services;

public interface IAiRiskSummaryService
{
    Task<AiRiskSummaryResponseDto?> GenerateSummaryAsync(int transactionId);
}
