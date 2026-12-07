using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetExportLicenseRecommendations>))]
public sealed class XAmzTargetExportLicenseRecommendations : OpenStringEnum<XAmzTargetExportLicenseRecommendations>
{
    private XAmzTargetExportLicenseRecommendations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetExportLicenseRecommendations ComputeOptimizerServiceExportLicenseRecommendations = new(
        "ComputeOptimizerService.ExportLicenseRecommendations");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceExportLicenseRecommendations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceExportLicenseRecommendations => onComputeOptimizerServiceExportLicenseRecommendations(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceExportLicenseRecommendations, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceExportLicenseRecommendations) onComputeOptimizerServiceExportLicenseRecommendations();
        else otherwise(Value);
    }
}
