using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.Operations;

/// <summary>
/// The inputs of the ExportRdsDatabaseRecommendations operation.
/// </summary>
public sealed record ExportRdsDatabaseRecommendationsOperationRequest
{
    public required XAmzTargetExportRdsDatabaseRecommendations XAmzTarget { get; init; }
}
