using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the ExportEcsServiceRecommendations operation.
/// </summary>
public sealed record ExportEcsServiceRecommendationsOperationRequest
{
    public required XAmzTargetExportEcsServiceRecommendations XAmzTarget { get; init; }
}
