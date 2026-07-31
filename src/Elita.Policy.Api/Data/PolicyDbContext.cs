using Elita.Policy.Api.Models;
using Microsoft.EntityFrameworkCore;
using PolicyEntity = Elita.Policy.Api.Models.Policy;

namespace Elita.Policy.Api.Data;

/// <summary>Entity Framework context for Elita policy data.</summary>
public sealed class PolicyDbContext(DbContextOptions<PolicyDbContext> options) : DbContext(options)
{
    public DbSet<PolicyEntity> Policies => Set<PolicyEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var policy = modelBuilder.Entity<PolicyEntity>();
        policy.ToTable("Policy");
        policy.HasKey(x => x.PolicyId);
        policy.HasIndex(x => x.PolicyNumber).IsUnique();
        policy.Property(x => x.PolicyNumber).HasMaxLength(20).IsRequired();
        policy.Property(x => x.CustomerId).HasMaxLength(50).IsRequired();
        policy.Property(x => x.PlanId).HasMaxLength(50).IsRequired();
        policy.Property(x => x.DealerId).HasMaxLength(50).IsRequired();
        policy.Property(x => x.PolicyStatus).HasMaxLength(20).IsRequired();
        policy.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
        policy.Property(x => x.PaymentStatus).HasMaxLength(20).IsRequired();
        policy.Property(x => x.TotalPremium).HasPrecision(18, 2);
    }
}
