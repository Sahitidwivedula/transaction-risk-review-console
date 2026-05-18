using Microsoft.EntityFrameworkCore;
using TransactionRisk.Api.Models;

namespace TransactionRisk.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<RiskFlag> RiskFlags => Set<RiskFlag>();
    public DbSet<ReviewAction> ReviewActions => Set<ReviewAction>();
    public DbSet<CustomerTransactionHistory> CustomerTransactionHistories => Set<CustomerTransactionHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.Property(x => x.Amount).HasColumnType("decimal(18,2)");
            entity.Property(x => x.TransactionReference).HasMaxLength(40);
            entity.Property(x => x.CustomerName).HasMaxLength(120);
            entity.Property(x => x.Merchant).HasMaxLength(120);
            entity.HasIndex(x => x.RiskLevel);
            entity.HasIndex(x => x.Status);
            entity.HasIndex(x => x.TransactionReference).IsUnique();
        });

        modelBuilder.Entity<CustomerTransactionHistory>()
            .Property(x => x.Amount).HasColumnType("decimal(18,2)");

        modelBuilder.Entity<RiskFlag>()
            .HasOne(x => x.Transaction)
            .WithMany(x => x.RiskFlags)
            .HasForeignKey(x => x.TransactionId);

        modelBuilder.Entity<ReviewAction>()
            .HasOne(x => x.Transaction)
            .WithMany(x => x.ReviewActions)
            .HasForeignKey(x => x.TransactionId);

        modelBuilder.Entity<CustomerTransactionHistory>()
            .HasOne(x => x.Transaction)
            .WithMany(x => x.CustomerTransactionHistory)
            .HasForeignKey(x => x.TransactionId);
    }
}
