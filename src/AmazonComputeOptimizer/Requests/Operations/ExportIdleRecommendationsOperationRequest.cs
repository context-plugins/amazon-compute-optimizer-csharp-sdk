using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.Operations;

/// <summary>
/// The inputs of the ExportIdleRecommendations operation.
/// </summary>
public sealed record ExportIdleRecommendationsOperationRequest
{
    public required XAmzTargetExportIdleRecommendations XAmzTarget { get; init; }
}
