using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The finding classification of an Amazon ECS service. Findings for Amazon ECS services include: Underprovisioned — When Compute Optimizer detects that there’s not enough memory or CPU, an Amazon ECS service is considered under-provisioned. An under-provisioned service might result in poor application performance. Overprovisioned — When Compute Optimizer detects that there’s excessive memory or CPU, an Amazon ECS service is considered over-provisioned. An over-provisioned service might result in additional infrastructure costs. Optimized — When both the CPU and memory of your Amazon ECS service
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FindingEcsServiceRecommendation>))]
public sealed class FindingEcsServiceRecommendation : OpenStringEnum<FindingEcsServiceRecommendation>
{
    private FindingEcsServiceRecommendation(string value) : base(value)
    {
    }

    public static readonly FindingEcsServiceRecommendation Optimized = new("Optimized");

    public static readonly FindingEcsServiceRecommendation Underprovisioned = new("Underprovisioned");

    public static readonly FindingEcsServiceRecommendation Overprovisioned = new("Overprovisioned");

    public TResult Match<TResult>(Func<TResult> onOptimized,
        Func<TResult> onUnderprovisioned,
        Func<TResult> onOverprovisioned,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Optimized => onOptimized(),
            _ when this == Underprovisioned => onUnderprovisioned(),
            _ when this == Overprovisioned => onOverprovisioned(),
            _ => otherwise(Value)
        };

    public void Match(Action onOptimized, Action onUnderprovisioned, Action onOverprovisioned, Action<string> otherwise)
    {
        if (this == Optimized) onOptimized();
        else if (this == Underprovisioned) onUnderprovisioned();
        else if (this == Overprovisioned) onOverprovisioned();
        else otherwise(Value);
    }
}
