using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.Operations;

/// <summary>
/// The inputs of the GetEnrollmentConfiguration operation.
/// </summary>
public sealed record GetEnrollmentConfigurationRequest
{
    public required XAmzTargetGetEnrollmentConfiguration XAmzTarget { get; init; }
}
