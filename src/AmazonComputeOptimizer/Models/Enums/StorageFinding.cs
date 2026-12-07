using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The finding classification of Amazon RDS DB instance storage. For more information about finding classifications, see Finding classifications for Aurora and RDS databases in the Compute Optimizer User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StorageFinding>))]
public sealed class StorageFinding : OpenStringEnum<StorageFinding>
{
    private StorageFinding(string value) : base(value)
    {
    }

    public static readonly StorageFinding Optimized = new("Optimized");

    public static readonly StorageFinding Underprovisioned = new("Underprovisioned");

    public static readonly StorageFinding Overprovisioned = new("Overprovisioned");

    public static readonly StorageFinding NotOptimized = new("NotOptimized");

    public TResult Match<TResult>(Func<TResult> onOptimized,
        Func<TResult> onUnderprovisioned,
        Func<TResult> onOverprovisioned,
        Func<TResult> onNotOptimized,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Optimized => onOptimized(),
            _ when this == Underprovisioned => onUnderprovisioned(),
            _ when this == Overprovisioned => onOverprovisioned(),
            _ when this == NotOptimized => onNotOptimized(),
            _ => otherwise(Value)
        };

    public void Match(Action onOptimized,
        Action onUnderprovisioned,
        Action onOverprovisioned,
        Action onNotOptimized,
        Action<string> otherwise)
    {
        if (this == Optimized) onOptimized();
        else if (this == Underprovisioned) onUnderprovisioned();
        else if (this == Overprovisioned) onOverprovisioned();
        else if (this == NotOptimized) onNotOptimized();
        else otherwise(Value);
    }
}
