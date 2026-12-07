using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The finding classification of the instance. Findings for instances include: Underprovisioned —An instance is considered under-provisioned when at least one specification of your instance, such as CPU, memory, or network, does not meet the performance requirements of your workload. Under-provisioned instances may lead to poor application performance. Overprovisioned —An instance is considered over-provisioned when at least one specification of your instance, such as CPU, memory, or network, can be sized down while still meeting the performance requirements of your workload, and no specification
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FindingInstanceRecommendation>))]
public sealed class FindingInstanceRecommendation : OpenStringEnum<FindingInstanceRecommendation>
{
    private FindingInstanceRecommendation(string value) : base(value)
    {
    }

    public static readonly FindingInstanceRecommendation Underprovisioned = new("Underprovisioned");

    public static readonly FindingInstanceRecommendation Overprovisioned = new("Overprovisioned");

    public static readonly FindingInstanceRecommendation Optimized = new("Optimized");

    public static readonly FindingInstanceRecommendation NotOptimized = new("NotOptimized");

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
