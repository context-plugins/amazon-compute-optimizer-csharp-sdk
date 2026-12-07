using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AutomationEventApi;

/// <summary>
/// The inputs of the ListAutomationEvents operation.
/// </summary>
public sealed record ListAutomationEventsOperationRequest
{
    public required XAmzTargetListAutomationEvents XAmzTarget { get; init; }
}
