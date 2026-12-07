using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the ExportLambdaFunctionRecommendations operation.
/// </summary>
public sealed record ExportLambdaFunctionRecommendationsOperationRequest
{
    public required XAmzTargetExportLambdaFunctionRecommendations XAmzTarget { get; init; }
}
