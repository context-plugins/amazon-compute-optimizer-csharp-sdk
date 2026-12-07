using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AutomationRuleApi;

/// <summary>
/// The inputs of the CreateAutomationRule operation.
/// </summary>
public sealed record CreateAutomationRuleOperationRequest
{
    public required XAmzTargetAwsComputeOptimizerAutomationRuleApi XAmzTarget { get; init; }
}
