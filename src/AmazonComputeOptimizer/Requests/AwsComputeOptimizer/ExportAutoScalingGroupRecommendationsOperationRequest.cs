using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the ExportAutoScalingGroupRecommendations operation.
/// </summary>
public sealed record ExportAutoScalingGroupRecommendationsOperationRequest
{
    public required XAmzTargetExportAutoScalingGroupRecommendations XAmzTarget { get; init; }
}
