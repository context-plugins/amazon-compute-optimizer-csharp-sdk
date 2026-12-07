using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// Describes the source for calculation of savings opportunity for Lambda functions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceLambdaSavingsEstimationMode>))]
public sealed class SourceLambdaSavingsEstimationMode : OpenStringEnum<SourceLambdaSavingsEstimationMode>
{
    private SourceLambdaSavingsEstimationMode(string value) : base(value)
    {
    }

    public static readonly SourceLambdaSavingsEstimationMode PublicPricing = new("PublicPricing");

    public static readonly SourceLambdaSavingsEstimationMode CostExplorerRightsizing = new("CostExplorerRightsizing");

    public static readonly SourceLambdaSavingsEstimationMode CostOptimizationHub = new("CostOptimizationHub");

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
