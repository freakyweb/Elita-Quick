namespace Elita.Policy.Api.Models;

public sealed record CreatePolicyRequest(
    string CustomerId, string PlanId, string DealerId, string PolicyStatus,
    DateOnly PolicyStartDate, DateOnly PolicyEndDate, DateOnly PurchaseDate,
    decimal TotalPremium, string CurrencyCode, string PaymentStatus);

public sealed record UpdatePolicyRequest(
    string? CustomerId, string? PlanId, string? DealerId, string? PolicyStatus,
    DateOnly? PolicyStartDate, DateOnly? PolicyEndDate, DateOnly? PurchaseDate,
    decimal? TotalPremium, string? CurrencyCode, string? PaymentStatus);

public sealed record PolicyQuery(int PageNumber = 1, int PageSize = 25, string? PolicyStatus = null, string? PolicyNumber = null);

public sealed record PolicyResponse(
    int PolicyId, string PolicyNumber, string CustomerId, string PlanId, string DealerId,
    string PolicyStatus, DateOnly PolicyStartDate, DateOnly PolicyEndDate,
    DateOnly PurchaseDate, decimal TotalPremium, string CurrencyCode, string PaymentStatus);

public sealed record PagedResult<T>(IReadOnlyCollection<T> Items, int PageNumber, int PageSize, int TotalCount);
