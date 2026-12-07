using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AutomationRuleApi;

/// <summary>
/// The inputs of the UpdateAutomationRule operation.
/// </summary>
public sealed record UpdateAutomationRuleOperationRequest
{
    public required XAmzTargetUpdateAutomationRule XAmzTarget { get; init; }
}
