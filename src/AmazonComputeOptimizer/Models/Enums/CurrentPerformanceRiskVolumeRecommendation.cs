using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The risk of the current EBS volume not meeting the performance needs of its workloads. The higher the risk, the more likely the current EBS volume doesn't have sufficient capacity.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CurrentPerformanceRiskVolumeRecommendation>))]
public sealed class CurrentPerformanceRiskVolumeRecommendation : OpenStringEnum<CurrentPerformanceRiskVolumeRecommendation>
{
    private CurrentPerformanceRiskVolumeRecommendation(string value) : base(value)
    {
    }

    public static readonly CurrentPerformanceRiskVolumeRecommendation VeryLow = new("VeryLow");

    public static readonly CurrentPerformanceRiskVolumeRecommendation Low = new("Low");

    public static readonly CurrentPerformanceRiskVolumeRecommendation Medium = new("Medium");

    public static readonly CurrentPerformanceRiskVolumeRecommendation High = new("High");

    public TResult Match<TResult>(Func<TResult> onVeryLow,
        Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VeryLow => onVeryLow(),
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onVeryLow, Action onLow, Action onMedium, Action onHigh, Action<string> otherwise)
    {
        if (this == VeryLow) onVeryLow();
        else if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
