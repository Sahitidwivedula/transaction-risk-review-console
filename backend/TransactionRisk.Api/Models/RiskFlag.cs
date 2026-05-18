namespace TransactionRisk.Api.Models;

public class RiskFlag
{
    public int Id { get; set; }
    public int TransactionId { get; set; }
    public string FlagType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public RiskLevel Severity { get; set; }
    public Transaction? Transaction { get; set; }
}
