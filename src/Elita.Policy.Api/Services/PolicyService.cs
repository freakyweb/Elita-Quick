using Elita.Policy.Api.Data;
using Elita.Policy.Api.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PolicyEntity = Elita.Policy.Api.Models.Policy;

namespace Elita.Policy.Api.Services;

public interface IPolicyService
{
    Task<PagedResult<PolicyResponse>> GetAllAsync(PolicyQuery query, CancellationToken cancellationToken);
    Task<PolicyResponse?> GetByIdAsync(int policyId, CancellationToken cancellationToken);
    Task<PolicyResponse> CreateAsync(CreatePolicyRequest request, CancellationToken cancellationToken);
    Task<PolicyResponse?> UpdateAsync(int policyId, UpdatePolicyRequest request, CancellationToken cancellationToken);
    Task<bool> CancelAsync(int policyId, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int policyId, CancellationToken cancellationToken);
}

/// <summary>Coordinates policy persistence and applies policy lifecycle rules.</summary>
public sealed class PolicyService(
    PolicyDbContext dbContext,
    IValidator<CreatePolicyRequest> createValidator,
    IValidator<UpdatePolicyRequest> updateValidator,
    ILogger<PolicyService> logger) : IPolicyService
{
    private const string CancelledStatus = "Cancelled";

    public async Task<PagedResult<PolicyResponse>> GetAllAsync(PolicyQuery query, CancellationToken cancellationToken)
    {
        var pageNumber = Math.Max(query.PageNumber, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);
        IQueryable<PolicyEntity> policies = dbContext.Policies.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.PolicyStatus))
            policies = policies.Where(x => x.PolicyStatus == query.PolicyStatus);
        if (!string.IsNullOrWhiteSpace(query.PolicyNumber))
            policies = policies.Where(x => x.PolicyNumber == query.PolicyNumber);

        var totalCount = await policies.CountAsync(cancellationToken);
        var items = await policies.OrderBy(x => x.PolicyId).Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(x => ToResponse(x)).ToListAsync(cancellationToken);
        return new PagedResult<PolicyResponse>(items, pageNumber, pageSize, totalCount);
    }

    public Task<PolicyResponse?> GetByIdAsync(int policyId, CancellationToken cancellationToken) =>
        dbContext.Policies.AsNoTracking().Where(x => x.PolicyId == policyId).Select(x => ToResponse(x))
            .SingleOrDefaultAsync(cancellationToken);

    public async Task<PolicyResponse> CreateAsync(CreatePolicyRequest request, CancellationToken cancellationToken)
    {
        await createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var policy = new PolicyEntity
        {
            PolicyNumber = await GeneratePolicyNumberAsync(cancellationToken), CustomerId = request.CustomerId,
            PlanId = request.PlanId, DealerId = request.DealerId, PolicyStatus = request.PolicyStatus,
            PolicyStartDate = request.PolicyStartDate, PolicyEndDate = request.PolicyEndDate,
            PurchaseDate = request.PurchaseDate, TotalPremium = request.TotalPremium,
            CurrencyCode = request.CurrencyCode.ToUpperInvariant(), PaymentStatus = request.PaymentStatus
        };
        dbContext.Policies.Add(policy);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Created policy {PolicyNumber} with id {PolicyId}", policy.PolicyNumber, policy.PolicyId);
        return ToResponse(policy);
    }

    public async Task<PolicyResponse?> UpdateAsync(int policyId, UpdatePolicyRequest request, CancellationToken cancellationToken)
    {
        await updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var policy = await dbContext.Policies.SingleOrDefaultAsync(x => x.PolicyId == policyId, cancellationToken);
        if (policy is null) return null;
        ApplyUpdate(policy, request);
        if (policy.PolicyEndDate <= policy.PolicyStartDate)
            throw new ValidationException("PolicyEndDate must be after PolicyStartDate.");
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Updated policy {PolicyNumber}", policy.PolicyNumber);
        return ToResponse(policy);
    }

    public async Task<bool> CancelAsync(int policyId, CancellationToken cancellationToken)
    {
        var policy = await dbContext.Policies.SingleOrDefaultAsync(x => x.PolicyId == policyId, cancellationToken);
        if (policy is null) return false;
        policy.PolicyStatus = CancelledStatus;
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Cancelled policy {PolicyNumber}", policy.PolicyNumber);
        return true;
    }

    public async Task<bool> DeleteAsync(int policyId, CancellationToken cancellationToken)
    {
        var policy = await dbContext.Policies.SingleOrDefaultAsync(x => x.PolicyId == policyId, cancellationToken);
        if (policy is null) return false;
        dbContext.Policies.Remove(policy);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogWarning("Deleted policy {PolicyNumber}", policy.PolicyNumber);
        return true;
    }

    private async Task<string> GeneratePolicyNumberAsync(CancellationToken cancellationToken)
    {
        var year = DateTime.UtcNow.Year;
        var prefix = $"POL-{year}-";
        var latest = await dbContext.Policies.Where(x => x.PolicyNumber.StartsWith(prefix))
            .OrderByDescending(x => x.PolicyNumber).Select(x => x.PolicyNumber).FirstOrDefaultAsync(cancellationToken);
        var sequence = latest is null ? 1 : int.Parse(latest[prefix.Length..]) + 1;
        return $"{prefix}{sequence:D6}";
    }

    private static void ApplyUpdate(PolicyEntity policy, UpdatePolicyRequest request)
    {
        policy.CustomerId = request.CustomerId ?? policy.CustomerId;
        policy.PlanId = request.PlanId ?? policy.PlanId;
        policy.DealerId = request.DealerId ?? policy.DealerId;
        policy.PolicyStatus = request.PolicyStatus ?? policy.PolicyStatus;
        policy.PolicyStartDate = request.PolicyStartDate ?? policy.PolicyStartDate;
        policy.PolicyEndDate = request.PolicyEndDate ?? policy.PolicyEndDate;
        policy.PurchaseDate = request.PurchaseDate ?? policy.PurchaseDate;
        policy.TotalPremium = request.TotalPremium ?? policy.TotalPremium;
        policy.CurrencyCode = request.CurrencyCode?.ToUpperInvariant() ?? policy.CurrencyCode;
        policy.PaymentStatus = request.PaymentStatus ?? policy.PaymentStatus;
    }

    private static PolicyResponse ToResponse(PolicyEntity policy) => new(policy.PolicyId, policy.PolicyNumber, policy.CustomerId,
        policy.PlanId, policy.DealerId, policy.PolicyStatus, policy.PolicyStartDate, policy.PolicyEndDate,
        policy.PurchaseDate, policy.TotalPremium, policy.CurrencyCode, policy.PaymentStatus);
}
