using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The performance risk for the current DB instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CurrentInstancePerformanceRisk>))]
public sealed class CurrentInstancePerformanceRisk : OpenStringEnum<CurrentInstancePerformanceRisk>
{
    private CurrentInstancePerformanceRisk(string value) : base(value)
    {
    }

    public static readonly CurrentInstancePerformanceRisk VeryLow = new("VeryLow");

    public static readonly CurrentInstancePerformanceRisk Low = new("Low");

    public static readonly CurrentInstancePerformanceRisk Medium = new("Medium");

    public static readonly CurrentInstancePerformanceRisk High = new("High");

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
