using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The level of variation in monthly I/O costs for the current DB storage configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CurrentStorageEstimatedMonthlyVolumeIoPsCostVariation>))]
public sealed class CurrentStorageEstimatedMonthlyVolumeIoPsCostVariation : OpenStringEnum<CurrentStorageEstimatedMonthlyVolumeIoPsCostVariation>
{
    private CurrentStorageEstimatedMonthlyVolumeIoPsCostVariation(string value) : base(value)
    {
    }

    public static readonly CurrentStorageEstimatedMonthlyVolumeIoPsCostVariation None = new("None");

    public static readonly CurrentStorageEstimatedMonthlyVolumeIoPsCostVariation Low = new("Low");

    public static readonly CurrentStorageEstimatedMonthlyVolumeIoPsCostVariation Medium = new("Medium");

    public static readonly CurrentStorageEstimatedMonthlyVolumeIoPsCostVariation High = new("High");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onLow, Action onMedium, Action onHigh, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
