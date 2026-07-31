using Elita.Policy.Api.Models;
using FluentValidation;

namespace Elita.Policy.Api.Services;

public sealed class CreatePolicyRequestValidator : AbstractValidator<CreatePolicyRequest>
{
    public CreatePolicyRequestValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty().MaximumLength(50);
        RuleFor(x => x.PlanId).NotEmpty().MaximumLength(50);
        RuleFor(x => x.DealerId).NotEmpty().MaximumLength(50);
        RuleFor(x => x.PolicyStatus).NotEmpty().MaximumLength(20);
        RuleFor(x => x.PolicyEndDate).GreaterThan(x => x.PolicyStartDate);
        RuleFor(x => x.TotalPremium).GreaterThanOrEqualTo(0).PrecisionScale(18, 2, false);
        RuleFor(x => x.CurrencyCode).Length(3);
        RuleFor(x => x.PaymentStatus).NotEmpty().MaximumLength(20);
    }
}

public sealed class UpdatePolicyRequestValidator : AbstractValidator<UpdatePolicyRequest>
{
    public UpdatePolicyRequestValidator()
    {
        RuleFor(x => x).Must(HasUpdate).WithMessage("At least one policy field must be supplied.");
        RuleFor(x => x.CustomerId).MaximumLength(50).When(x => x.CustomerId is not null);
        RuleFor(x => x.PlanId).MaximumLength(50).When(x => x.PlanId is not null);
        RuleFor(x => x.DealerId).MaximumLength(50).When(x => x.DealerId is not null);
        RuleFor(x => x.PolicyStatus).MaximumLength(20).When(x => x.PolicyStatus is not null);
        RuleFor(x => x.CurrencyCode).Length(3).When(x => x.CurrencyCode is not null);
        RuleFor(x => x.PaymentStatus).MaximumLength(20).When(x => x.PaymentStatus is not null);
        RuleFor(x => x.TotalPremium).GreaterThanOrEqualTo(0).PrecisionScale(18, 2, false).When(x => x.TotalPremium.HasValue);
    }

    private static bool HasUpdate(UpdatePolicyRequest request) => request.CustomerId is not null || request.PlanId is not null ||
        request.DealerId is not null || request.PolicyStatus is not null || request.PolicyStartDate.HasValue ||
        request.PolicyEndDate.HasValue || request.PurchaseDate.HasValue || request.TotalPremium.HasValue ||
        request.CurrencyCode is not null || request.PaymentStatus is not null;
}
