using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.Operations;

/// <summary>
/// The inputs of the ListAutomationRulePreview operation.
/// </summary>
public sealed record ListAutomationRulePreviewOperationRequest
{
    public required XAmzTargetListAutomationRulePreview XAmzTarget { get; init; }
}
