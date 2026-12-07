using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.Operations;

/// <summary>
/// The inputs of the RollbackAutomationEvent operation.
/// </summary>
public sealed record RollbackAutomationEventOperationRequest
{
    public required XAmzTargetAwsComputeOptimizerOperationsApi XAmzTarget { get; init; }
}
