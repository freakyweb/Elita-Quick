namespace Elita.Policy.Api.Models;

/// <summary>Represents an insurance policy persisted in the policy database.</summary>
public sealed class Policy
{
    public int PolicyId { get; set; }
    public string PolicyNumber { get; set; } = null!;
    public string CustomerId { get; set; } = null!;
    public string PlanId { get; set; } = null!;
    public string DealerId { get; set; } = null!;
    public string PolicyStatus { get; set; } = null!;
    public DateOnly PolicyStartDate { get; set; }
    public DateOnly PolicyEndDate { get; set; }
    public DateOnly PurchaseDate { get; set; }
    public decimal TotalPremium { get; set; }
    public string CurrencyCode { get; set; } = null!;
    public string PaymentStatus { get; set; } = null!;
}
