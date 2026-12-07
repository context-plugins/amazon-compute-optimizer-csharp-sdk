using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AutomationEventApi;

/// <summary>
/// The inputs of the GetAutomationEvent operation.
/// </summary>
public sealed record GetAutomationEventOperationRequest
{
    public required XAmzTargetAwsComputeOptimizerAutomationEventApi XAmzTarget { get; init; }
}
