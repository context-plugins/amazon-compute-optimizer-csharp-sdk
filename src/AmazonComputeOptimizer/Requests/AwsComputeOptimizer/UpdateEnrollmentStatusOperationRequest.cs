using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the UpdateEnrollmentStatus operation.
/// </summary>
public sealed record UpdateEnrollmentStatusOperationRequest
{
    public required XAmzTargetUpdateEnrollmentStatus XAmzTarget { get; init; }
}
