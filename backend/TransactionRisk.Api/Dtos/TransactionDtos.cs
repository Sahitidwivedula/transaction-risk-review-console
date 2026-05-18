using System.ComponentModel.DataAnnotations;

namespace TransactionRisk.Api.Dtos;

public record RiskFlagDto(int Id, string FlagType, string Description, string Severity);
public record ReviewActionDto(int Id, string Action, string Notes, string ReviewedBy, DateTime ReviewedAt);
public record CustomerTransactionHistoryDto(int Id, string Merchant, string Country, decimal Amount, DateTime TransactionDate);

public record TransactionDto(
    int Id,
    string TransactionReference,
    string CustomerName,
    string AccountNumberMasked,
    decimal Amount,
    string Merchant,
    string Country,
    DateTime TransactionDate,
    int RiskScore,
    string RiskLevel,
    string Status,
    DateTime CreatedAt,
    List<RiskFlagDto> RiskFlags,
    List<ReviewActionDto> ReviewActions,
    List<CustomerTransactionHistoryDto> CustomerTransactionHistory
);

public record ReviewRequestDto(
    [Required(ErrorMessage = "Analyst notes are required.")]
    [MinLength(3, ErrorMessage = "Analyst notes must be at least 3 characters.")]
    [MaxLength(500, ErrorMessage = "Analyst notes cannot exceed 500 characters.")]
    string Notes,

    [Required(ErrorMessage = "Analyst name is required.")]
    [MaxLength(120, ErrorMessage = "Analyst name cannot exceed 120 characters.")]
    string ReviewedBy
);

public record DashboardSummaryDto(int TotalTransactions, int PendingReviews, int Approved, int Escalated, int HighRisk);
public record AiRiskSummaryResponseDto(int TransactionId, string Summary);
