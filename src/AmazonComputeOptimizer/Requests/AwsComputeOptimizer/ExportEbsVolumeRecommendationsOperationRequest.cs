using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the ExportEbsVolumeRecommendations operation.
/// </summary>
public sealed record ExportEbsVolumeRecommendationsOperationRequest
{
    public required XAmzTargetExportEbsVolumeRecommendations XAmzTarget { get; init; }
}
