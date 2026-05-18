namespace TransactionRisk.Api.Models;

public class Transaction
{
    public int Id { get; set; }
    public string TransactionReference { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string AccountNumberMasked { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Merchant { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; }
    public int RiskScore { get; set; }
    public RiskLevel RiskLevel { get; set; }
    public TransactionStatus Status { get; set; } = TransactionStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<RiskFlag> RiskFlags { get; set; } = new();
    public List<ReviewAction> ReviewActions { get; set; } = new();
    public List<CustomerTransactionHistory> CustomerTransactionHistory { get; set; } = new();
}
