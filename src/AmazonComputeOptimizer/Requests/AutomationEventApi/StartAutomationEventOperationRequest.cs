using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AutomationEventApi;

/// <summary>
/// The inputs of the StartAutomationEvent operation.
/// </summary>
public sealed record StartAutomationEventOperationRequest
{
    public required XAmzTargetStartAutomationEvent XAmzTarget { get; init; }
}
