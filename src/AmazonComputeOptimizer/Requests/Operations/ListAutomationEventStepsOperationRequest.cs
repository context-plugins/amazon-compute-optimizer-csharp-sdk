using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.Operations;

/// <summary>
/// The inputs of the ListAutomationEventSteps operation.
/// </summary>
public sealed record ListAutomationEventStepsOperationRequest
{
    public required XAmzTargetListAutomationEventSteps XAmzTarget { get; init; }
}
