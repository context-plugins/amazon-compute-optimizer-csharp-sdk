using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The finding classification of the volume. Findings for volumes include: NotOptimized —A volume is considered not optimized when Compute Optimizer identifies a recommendation that can provide better performance for your workload. Optimized —An volume is considered optimized when Compute Optimizer determines that the volume is correctly provisioned to run your workload based on the chosen volume type. For optimized resources, Compute Optimizer might recommend a new generation volume type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FindingVolumeRecommendation>))]
public sealed class FindingVolumeRecommendation : OpenStringEnum<FindingVolumeRecommendation>
{
    private FindingVolumeRecommendation(string value) : base(value)
    {
    }

    public static readonly FindingVolumeRecommendation Optimized = new("Optimized");

    public static readonly FindingVolumeRecommendation NotOptimized = new("NotOptimized");

    public TResult Match<TResult>(Func<TResult> onOptimized,
        Func<TResult> onNotOptimized,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Optimized => onOptimized(),
            _ when this == NotOptimized => onNotOptimized(),
            _ => otherwise(Value)
        };

    public void Match(Action onOptimized, Action onNotOptimized, Action<string> otherwise)
    {
        if (this == Optimized) onOptimized();
        else if (this == NotOptimized) onNotOptimized();
        else otherwise(Value);
    }
}
