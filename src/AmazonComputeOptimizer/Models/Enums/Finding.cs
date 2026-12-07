using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The finding classification of the Auto Scaling group. Findings for Auto Scaling groups include: NotOptimized —An Auto Scaling group is considered not optimized when Compute Optimizer identifies a recommendation that can provide better performance for your workload. Optimized —An Auto Scaling group is considered optimized when Compute Optimizer determines that the group is correctly provisioned to run your workload based on the chosen instance type. For optimized resources, Compute Optimizer might recommend a new generation instance type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Finding>))]
public sealed class Finding : OpenStringEnum<Finding>
{
    private Finding(string value) : base(value)
    {
    }

    public static readonly Finding Underprovisioned = new("Underprovisioned");

    public static readonly Finding Overprovisioned = new("Overprovisioned");

    public static readonly Finding Optimized = new("Optimized");

    public static readonly Finding NotOptimized = new("NotOptimized");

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
