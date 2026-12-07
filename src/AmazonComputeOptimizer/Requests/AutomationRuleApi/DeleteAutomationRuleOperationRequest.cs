using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AutomationRuleApi;

/// <summary>
/// The inputs of the DeleteAutomationRule operation.
/// </summary>
public sealed record DeleteAutomationRuleOperationRequest
{
    public required XAmzTargetDeleteAutomationRule XAmzTarget { get; init; }
}
