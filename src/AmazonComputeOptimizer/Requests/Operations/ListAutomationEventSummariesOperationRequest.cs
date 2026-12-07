using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.Operations;

/// <summary>
/// The inputs of the ListAutomationEventSummaries operation.
/// </summary>
public sealed record ListAutomationEventSummariesOperationRequest
{
    public required XAmzTargetListAutomationEventSummaries XAmzTarget { get; init; }
}
