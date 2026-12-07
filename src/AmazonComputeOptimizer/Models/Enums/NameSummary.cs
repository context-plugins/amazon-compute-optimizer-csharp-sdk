using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The finding classification of the recommendation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameSummary>))]
public sealed class NameSummary : OpenStringEnum<NameSummary>
{
    private NameSummary(string value) : base(value)
    {
    }

    public static readonly NameSummary Underprovisioned = new("Underprovisioned");

    public static readonly NameSummary Overprovisioned = new("Overprovisioned");

    public static readonly NameSummary Optimized = new("Optimized");

    public static readonly NameSummary NotOptimized = new("NotOptimized");

    public TResult Match<TResult>(Func<TResult> onUnderprovisioned,
        Func<TResult> onOverprovisioned,
        Func<TResult> onOptimized,
        Func<TResult> onNotOptimized,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Underprovisioned => onUnderprovisioned(),
            _ when this == Overprovisioned => onOverprovisioned(),
            _ when this == Optimized => onOptimized(),
            _ when this == NotOptimized => onNotOptimized(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnderprovisioned,
        Action onOverprovisioned,
        Action onOptimized,
        Action onNotOptimized,
        Action<string> otherwise)
    {
        if (this == Underprovisioned) onUnderprovisioned();
        else if (this == Overprovisioned) onOverprovisioned();
        else if (this == Optimized) onOptimized();
        else if (this == NotOptimized) onNotOptimized();
        else otherwise(Value);
    }
}
