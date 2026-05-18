using Microsoft.EntityFrameworkCore;
using TransactionRisk.Api.Models;

namespace TransactionRisk.Api.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        if (await db.Transactions.AnyAsync()) return;

        var transactions = new List<Transaction>
        {
            new()
            {
                TransactionReference = "TXN-78291",
                CustomerName = "Maya Johnson",
                AccountNumberMasked = "****4821",
                Amount = 4850.75m,
                Merchant = "International Wire Transfer",
                Country = "Singapore",
                TransactionDate = DateTime.UtcNow.AddHours(-10),
                RiskScore = 92,
                RiskLevel = RiskLevel.High,
                Status = TransactionStatus.Pending,
                RiskFlags = new()
                {
                    new RiskFlag { FlagType = "New International Location", Description = "Transaction originated from a country not seen in the customer's prior activity.", Severity = RiskLevel.High },
                    new RiskFlag { FlagType = "Amount Spike", Description = "Transaction amount is significantly higher than the customer's 90-day average.", Severity = RiskLevel.High }
                },
                CustomerTransactionHistory = BuildHistory()
            },
            new()
            {
                TransactionReference = "TXN-98431",
                CustomerName = "Daniel Perez",
                AccountNumberMasked = "****1098",
                Amount = 780.10m,
                Merchant = "Electronics World",
                Country = "United States",
                TransactionDate = DateTime.UtcNow.AddHours(-7),
                RiskScore = 67,
                RiskLevel = RiskLevel.Medium,
                Status = TransactionStatus.Pending,
                RiskFlags = new()
                {
                    new RiskFlag { FlagType = "Merchant Category Change", Description = "Recent purchase category is inconsistent with normal transaction pattern.", Severity = RiskLevel.Medium }
                },
                CustomerTransactionHistory = BuildHistory()
            },
            new()
            {
                TransactionReference = "TXN-39218",
                CustomerName = "Priya Shah",
                AccountNumberMasked = "****7732",
                Amount = 125.25m,
                Merchant = "Grocery Market",
                Country = "United States",
                TransactionDate = DateTime.UtcNow.AddHours(-3),
                RiskScore = 28,
                RiskLevel = RiskLevel.Low,
                Status = TransactionStatus.Approved,
                RiskFlags = new()
                {
                    new RiskFlag { FlagType = "Velocity Check", Description = "Minor increase in transaction frequency, but amount and location are normal.", Severity = RiskLevel.Low }
                },
                ReviewActions = new()
                {
                    new ReviewAction { Action = TransactionStatus.Approved, Notes = "Reviewed customer pattern and approved.", ReviewedBy = "Demo Analyst", ReviewedAt = DateTime.UtcNow.AddHours(-1) }
                },
                CustomerTransactionHistory = BuildHistory()
            },
            new()
            {
                TransactionReference = "TXN-65127",
                CustomerName = "Alex Carter",
                AccountNumberMasked = "****2264",
                Amount = 2310.00m,
                Merchant = "Luxury Retail Group",
                Country = "Canada",
                TransactionDate = DateTime.UtcNow.AddHours(-15),
                RiskScore = 88,
                RiskLevel = RiskLevel.High,
                Status = TransactionStatus.Escalated,
                RiskFlags = new()
                {
                    new RiskFlag { FlagType = "High Value Purchase", Description = "Large purchase close to daily authorization limit.", Severity = RiskLevel.High },
                    new RiskFlag { FlagType = "Cross-Border Spend", Description = "Cross-border merchant not found in recent history.", Severity = RiskLevel.Medium }
                },
                ReviewActions = new()
                {
                    new ReviewAction { Action = TransactionStatus.Escalated, Notes = "Escalated due to high amount and location mismatch.", ReviewedBy = "Demo Analyst", ReviewedAt = DateTime.UtcNow.AddHours(-2) }
                },
                CustomerTransactionHistory = BuildHistory()
            }
        };

        db.Transactions.AddRange(transactions);
        await db.SaveChangesAsync();
    }

    private static List<CustomerTransactionHistory> BuildHistory() => new()
    {
        new CustomerTransactionHistory { Merchant = "Coffee Corner", Country = "United States", Amount = 8.42m, TransactionDate = DateTime.UtcNow.AddDays(-3) },
        new CustomerTransactionHistory { Merchant = "Fuel Station", Country = "United States", Amount = 52.19m, TransactionDate = DateTime.UtcNow.AddDays(-5) },
        new CustomerTransactionHistory { Merchant = "Online Marketplace", Country = "United States", Amount = 142.64m, TransactionDate = DateTime.UtcNow.AddDays(-9) }
    };
}
