using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.Operations;

/// <summary>
/// The inputs of the GetLicenseRecommendations operation.
/// </summary>
public sealed record GetLicenseRecommendationsOperationRequest
{
    public required XAmzTargetGetLicenseRecommendations XAmzTarget { get; init; }
}
