using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// Describes the source for calculating the savings opportunity for Amazon ECS services.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceEcsSavingsEstimationMode>))]
public sealed class SourceEcsSavingsEstimationMode : OpenStringEnum<SourceEcsSavingsEstimationMode>
{
    private SourceEcsSavingsEstimationMode(string value) : base(value)
    {
    }

    public static readonly SourceEcsSavingsEstimationMode PublicPricing = new("PublicPricing");

    public static readonly SourceEcsSavingsEstimationMode CostExplorerRightsizing = new("CostExplorerRightsizing");

    public static readonly SourceEcsSavingsEstimationMode CostOptimizationHub = new("CostOptimizationHub");

    public TResult Match<TResult>(Func<TResult> onPublicPricing,
        Func<TResult> onCostExplorerRightsizing,
        Func<TResult> onCostOptimizationHub,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PublicPricing => onPublicPricing(),
            _ when this == CostExplorerRightsizing => onCostExplorerRightsizing(),
            _ when this == CostOptimizationHub => onCostOptimizationHub(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublicPricing,
        Action onCostExplorerRightsizing,
        Action onCostOptimizationHub,
        Action<string> otherwise)
    {
        if (this == PublicPricing) onPublicPricing();
        else if (this == CostExplorerRightsizing) onCostExplorerRightsizing();
        else if (this == CostOptimizationHub) onCostOptimizationHub();
        else otherwise(Value);
    }
}
