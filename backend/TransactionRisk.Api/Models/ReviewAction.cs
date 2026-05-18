namespace TransactionRisk.Api.Models;

public class ReviewAction
{
    public int Id { get; set; }
    public int TransactionId { get; set; }
    public TransactionStatus Action { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string ReviewedBy { get; set; } = string.Empty;
    public DateTime ReviewedAt { get; set; } = DateTime.UtcNow;
    public Transaction? Transaction { get; set; }
}
