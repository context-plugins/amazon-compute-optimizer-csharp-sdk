using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.Operations;

/// <summary>
/// The inputs of the UpdateEnrollmentConfiguration operation.
/// </summary>
public sealed record UpdateEnrollmentConfigurationOperationRequest
{
    public required XAmzTargetUpdateEnrollmentConfiguration XAmzTarget { get; init; }
}
