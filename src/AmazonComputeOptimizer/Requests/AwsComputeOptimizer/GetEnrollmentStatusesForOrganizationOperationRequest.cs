using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the GetEnrollmentStatusesForOrganization operation.
/// </summary>
public sealed record GetEnrollmentStatusesForOrganizationOperationRequest
{
    public required XAmzTargetGetEnrollmentStatusesForOrganization XAmzTarget { get; init; }
}
