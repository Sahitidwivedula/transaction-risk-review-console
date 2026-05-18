using Microsoft.EntityFrameworkCore;
using TransactionRisk.Api.Data;
using TransactionRisk.Api.Dtos;
using TransactionRisk.Api.Models;

namespace TransactionRisk.Api.Services;

public class TransactionService : ITransactionService
{
    private readonly AppDbContext _db;
    private readonly ILogger<TransactionService> _logger;

    public TransactionService(AppDbContext db, ILogger<TransactionService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<List<TransactionDto>> GetTransactionsAsync(string? search, string? riskLevel, string? status)
    {
        _logger.LogInformation("Loading transactions. Search={Search}, RiskLevel={RiskLevel}, Status={Status}",
            search,
            riskLevel,
            status);

        var query = _db.Transactions
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.RiskFlags)
            .Include(x => x.ReviewActions)
            .Include(x => x.CustomerTransactionHistory)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.TransactionReference.Contains(term) ||
                                     x.CustomerName.Contains(term) ||
                                     x.Merchant.Contains(term) ||
                                     x.Country.Contains(term));
        }

        if (Enum.TryParse<RiskLevel>(riskLevel, ignoreCase: true, out var parsedRiskLevel))
            query = query.Where(x => x.RiskLevel == parsedRiskLevel);

        if (Enum.TryParse<TransactionStatus>(status, ignoreCase: true, out var parsedStatus))
            query = query.Where(x => x.Status == parsedStatus);

        var transactions = await query
            .OrderByDescending(x => x.RiskScore)
            .ThenByDescending(x => x.TransactionDate)
            .Take(50)
            .ToListAsync();

        _logger.LogInformation("Loaded {Count} transactions", transactions.Count);
        return transactions.Select(ToDto).ToList();
    }

    public async Task<TransactionDto?> GetTransactionByIdAsync(int id)
    {
        _logger.LogInformation("Loading transaction detail for TransactionId={TransactionId}", id);

        var transaction = await _db.Transactions
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.RiskFlags)
            .Include(x => x.ReviewActions)
            .Include(x => x.CustomerTransactionHistory)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (transaction is null)
        {
            _logger.LogWarning("TransactionId={TransactionId} was not found", id);
            return null;
        }

        transaction.ReviewActions = transaction.ReviewActions
            .OrderByDescending(a => a.ReviewedAt)
            .ToList();

        transaction.CustomerTransactionHistory = transaction.CustomerTransactionHistory
            .OrderByDescending(h => h.TransactionDate)
            .ToList();

        return ToDto(transaction);
    }

    public async Task<TransactionDto?> AddReviewActionAsync(int id, TransactionStatus action, ReviewRequestDto request)
    {
        _logger.LogInformation("Processing review action {Action} for TransactionId={TransactionId} by {ReviewedBy}",
            action,
            id,
            request.ReviewedBy);

        var transaction = await _db.Transactions
            .AsSplitQuery()
            .Include(x => x.RiskFlags)
            .Include(x => x.ReviewActions)
            .Include(x => x.CustomerTransactionHistory)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (transaction is null)
        {
            _logger.LogWarning("Cannot process {Action}. TransactionId={TransactionId} was not found", action, id);
            return null;
        }

        transaction.Status = action;
        transaction.ReviewActions.Add(new ReviewAction
        {
            TransactionId = id,
            Action = action,
            Notes = request.Notes.Trim(),
            ReviewedBy = request.ReviewedBy.Trim(),
            ReviewedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();

        _logger.LogInformation("Review action {Action} saved for TransactionId={TransactionId}", action, id);
        return ToDto(transaction);
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
    {
        _logger.LogInformation("Loading dashboard summary");

        var total = await _db.Transactions.CountAsync();
        var pending = await _db.Transactions.CountAsync(x => x.Status == TransactionStatus.Pending);
        var approved = await _db.Transactions.CountAsync(x => x.Status == TransactionStatus.Approved);
        var escalated = await _db.Transactions.CountAsync(x => x.Status == TransactionStatus.Escalated);
        var highRisk = await _db.Transactions.CountAsync(x => x.RiskLevel == RiskLevel.High);
        return new DashboardSummaryDto(total, pending, approved, escalated, highRisk);
    }

    private static TransactionDto ToDto(Transaction x) => new(
        x.Id,
        x.TransactionReference,
        x.CustomerName,
        x.AccountNumberMasked,
        x.Amount,
        x.Merchant,
        x.Country,
        x.TransactionDate,
        x.RiskScore,
        x.RiskLevel.ToString(),
        x.Status.ToString(),
        x.CreatedAt,
        x.RiskFlags.Select(f => new RiskFlagDto(f.Id, f.FlagType, f.Description, f.Severity.ToString())).ToList(),
        x.ReviewActions.OrderByDescending(a => a.ReviewedAt).Select(a => new ReviewActionDto(a.Id, a.Action.ToString(), a.Notes, a.ReviewedBy, a.ReviewedAt)).ToList(),
        x.CustomerTransactionHistory.OrderByDescending(h => h.TransactionDate).Select(h => new CustomerTransactionHistoryDto(h.Id, h.Merchant, h.Country, h.Amount, h.TransactionDate)).ToList()
    );
}
