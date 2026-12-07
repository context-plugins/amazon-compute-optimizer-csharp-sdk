using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The finding classification of the function. Findings for functions include: Optimized — The function is correctly provisioned to run your workload based on its current configuration and its utilization history. This finding classification does not include finding reason codes. NotOptimized — The function is performing at a higher level (over-provisioned) or at a lower level (under-provisioned) than required for your workload because its current configuration is not optimal. Over-provisioned resources might lead to unnecessary infrastructure cost, and under-provisioned resources might lead to p
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FindingLambdaFunctionRecommendation>))]
public sealed class FindingLambdaFunctionRecommendation : OpenStringEnum<FindingLambdaFunctionRecommendation>
{
    private FindingLambdaFunctionRecommendation(string value) : base(value)
    {
    }

    public static readonly FindingLambdaFunctionRecommendation Optimized = new("Optimized");

    public static readonly FindingLambdaFunctionRecommendation NotOptimized = new("NotOptimized");

    public static readonly FindingLambdaFunctionRecommendation Unavailable = new("Unavailable");

    public TResult Match<TResult>(Func<TResult> onOptimized,
        Func<TResult> onNotOptimized,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Optimized => onOptimized(),
            _ when this == NotOptimized => onNotOptimized(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onOptimized, Action onNotOptimized, Action onUnavailable, Action<string> otherwise)
    {
        if (this == Optimized) onOptimized();
        else if (this == NotOptimized) onNotOptimized();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
