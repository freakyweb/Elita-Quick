using Elita.Policy.Api.Models;
using Elita.Policy.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Elita.Policy.Api.Controllers;

/// <summary>Provides lifecycle operations for insurance policies.</summary>
[ApiController]
[Route("api/policies")]
public sealed class PolicyController(IPolicyService policyService) : ControllerBase
{
    /// <summary>Gets policies using page-based pagination and an optional status filter.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PolicyResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<PolicyResponse>>> GetAllPolicies([FromQuery] PolicyQuery query, CancellationToken cancellationToken)
        => Ok(await policyService.GetAllAsync(query, cancellationToken));

    /// <summary>Gets a policy by its database identifier.</summary>
    [HttpGet("{policyId:int}")]
    [ProducesResponseType(typeof(PolicyResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PolicyResponse>> GetPolicyById(int policyId, CancellationToken cancellationToken)
        => await policyService.GetByIdAsync(policyId, cancellationToken) is { } policy ? Ok(policy) : NotFound();

    /// <summary>Creates a policy and assigns a POL-YYYY-000001 policy number.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(PolicyResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PolicyResponse>> CreatePolicy(CreatePolicyRequest request, CancellationToken cancellationToken)
    {
        var policy = await policyService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetPolicyById), new { policyId = policy.PolicyId }, policy);
    }

    /// <summary>Updates any supplied policy fields.</summary>
    [HttpPatch("{policyId:int}")]
    [ProducesResponseType(typeof(PolicyResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PolicyResponse>> UpdatePolicy(int policyId, UpdatePolicyRequest request, CancellationToken cancellationToken)
        => await policyService.UpdateAsync(policyId, request, cancellationToken) is { } policy ? Ok(policy) : NotFound();

    /// <summary>Cancels a policy while retaining its audit history.</summary>
    [HttpPost("{policyId:int}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelPolicy(int policyId, CancellationToken cancellationToken)
        => await policyService.CancelAsync(policyId, cancellationToken) ? NoContent() : NotFound();

    /// <summary>Permanently deletes a policy.</summary>
    [HttpDelete("{policyId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePolicy(int policyId, CancellationToken cancellationToken)
        => await policyService.DeleteAsync(policyId, cancellationToken) ? NoContent() : NotFound();
}
