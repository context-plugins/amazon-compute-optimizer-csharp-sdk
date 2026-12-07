using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The finding classification of an Amazon Aurora and RDS DB instance. For more information about finding classifications, see Finding classifications for Aurora and RDS databases in the Compute Optimizer User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceFinding>))]
public sealed class InstanceFinding : OpenStringEnum<InstanceFinding>
{
    private InstanceFinding(string value) : base(value)
    {
    }

    public static readonly InstanceFinding Optimized = new("Optimized");

    public static readonly InstanceFinding Underprovisioned = new("Underprovisioned");

    public static readonly InstanceFinding Overprovisioned = new("Overprovisioned");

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
