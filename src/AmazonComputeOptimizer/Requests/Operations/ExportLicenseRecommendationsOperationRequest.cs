using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.Operations;

/// <summary>
/// The inputs of the ExportLicenseRecommendations operation.
/// </summary>
public sealed record ExportLicenseRecommendationsOperationRequest
{
    public required XAmzTargetExportLicenseRecommendations XAmzTarget { get; init; }
}
