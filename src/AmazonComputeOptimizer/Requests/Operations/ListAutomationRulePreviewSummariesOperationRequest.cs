using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.Operations;

/// <summary>
/// The inputs of the ListAutomationRulePreviewSummaries operation.
/// </summary>
public sealed record ListAutomationRulePreviewSummariesOperationRequest
{
    public required XAmzTargetListAutomationRulePreviewSummaries XAmzTarget { get; init; }
}
