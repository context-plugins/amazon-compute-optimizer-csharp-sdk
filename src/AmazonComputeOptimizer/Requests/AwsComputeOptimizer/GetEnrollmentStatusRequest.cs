using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the GetEnrollmentStatus operation.
/// </summary>
public sealed record GetEnrollmentStatusRequest
{
    public required XAmzTargetGetEnrollmentStatus XAmzTarget { get; init; }
}
