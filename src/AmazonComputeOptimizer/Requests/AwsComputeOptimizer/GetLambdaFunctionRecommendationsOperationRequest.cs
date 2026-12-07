using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the GetLambdaFunctionRecommendations operation.
/// </summary>
public sealed record GetLambdaFunctionRecommendationsOperationRequest
{
    public required XAmzTargetGetLambdaFunctionRecommendations XAmzTarget { get; init; }
}
