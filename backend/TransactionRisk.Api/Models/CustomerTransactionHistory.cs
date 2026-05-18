namespace TransactionRisk.Api.Models;

public class CustomerTransactionHistory
{
    public int Id { get; set; }
    public int TransactionId { get; set; }
    public string Merchant { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
    public Transaction? Transaction { get; set; }
}
