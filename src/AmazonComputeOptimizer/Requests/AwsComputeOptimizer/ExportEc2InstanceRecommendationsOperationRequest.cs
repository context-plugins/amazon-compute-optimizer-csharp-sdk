using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the ExportEc2InstanceRecommendations operation.
/// </summary>
public sealed record ExportEc2InstanceRecommendationsOperationRequest
{
    public required XAmzTargetExportEc2InstanceRecommendations XAmzTarget { get; init; }
}
