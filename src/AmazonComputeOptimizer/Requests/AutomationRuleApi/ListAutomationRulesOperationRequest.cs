using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AutomationRuleApi;

/// <summary>
/// The inputs of the ListAutomationRules operation.
/// </summary>
public sealed record ListAutomationRulesOperationRequest
{
    public required XAmzTargetListAutomationRules XAmzTarget { get; init; }
}
