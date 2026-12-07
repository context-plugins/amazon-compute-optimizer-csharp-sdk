using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the DescribeRecommendationExportJobs operation.
/// </summary>
public sealed record DescribeRecommendationExportJobsOperationRequest
{
    public required XAmzTargetDescribeRecommendationExportJobs XAmzTarget { get; init; }
}
