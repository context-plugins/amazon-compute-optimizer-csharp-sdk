using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the GetEbsVolumeRecommendations operation.
/// </summary>
public sealed record GetEbsVolumeRecommendationsOperationRequest
{
    public required XAmzTargetGetEbsVolumeRecommendations XAmzTarget { get; init; }
}
