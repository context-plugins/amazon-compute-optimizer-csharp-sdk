using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The risk of the current instance not meeting the performance needs of its workloads. The higher the risk, the more likely the current instance cannot meet the performance requirements of its workload.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CurrentPerformanceRiskInstanceRecommendation>))]
public sealed class CurrentPerformanceRiskInstanceRecommendation : OpenStringEnum<CurrentPerformanceRiskInstanceRecommendation>
{
    private CurrentPerformanceRiskInstanceRecommendation(string value) : base(value)
    {
    }

    public static readonly CurrentPerformanceRiskInstanceRecommendation VeryLow = new("VeryLow");

    public static readonly CurrentPerformanceRiskInstanceRecommendation Low = new("Low");

    public static readonly CurrentPerformanceRiskInstanceRecommendation Medium = new("Medium");

    public static readonly CurrentPerformanceRiskInstanceRecommendation High = new("High");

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
