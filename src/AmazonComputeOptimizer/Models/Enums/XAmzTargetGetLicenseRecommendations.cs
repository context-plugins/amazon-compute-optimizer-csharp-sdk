using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetLicenseRecommendations>))]
public sealed class XAmzTargetGetLicenseRecommendations : OpenStringEnum<XAmzTargetGetLicenseRecommendations>
{
    private XAmzTargetGetLicenseRecommendations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetLicenseRecommendations ComputeOptimizerServiceGetLicenseRecommendations = new(
        "ComputeOptimizerService.GetLicenseRecommendations");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceGetLicenseRecommendations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceGetLicenseRecommendations => onComputeOptimizerServiceGetLicenseRecommendations(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceGetLicenseRecommendations, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceGetLicenseRecommendations) onComputeOptimizerServiceGetLicenseRecommendations();
        else otherwise(Value);
    }
}
