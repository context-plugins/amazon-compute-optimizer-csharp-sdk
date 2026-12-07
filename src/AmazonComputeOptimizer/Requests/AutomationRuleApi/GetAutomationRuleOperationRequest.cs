using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AutomationRuleApi;

/// <summary>
/// The inputs of the GetAutomationRule operation.
/// </summary>
public sealed record GetAutomationRuleOperationRequest
{
    public required XAmzTargetGetAutomationRule XAmzTarget { get; init; }
}
