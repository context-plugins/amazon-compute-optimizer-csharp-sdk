using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The projected level of variation in monthly I/O costs for the DB storage recommendation option.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EstimatedMonthlyVolumeIoPsCostVariation>))]
public sealed class EstimatedMonthlyVolumeIoPsCostVariation : OpenStringEnum<EstimatedMonthlyVolumeIoPsCostVariation>
{
    private EstimatedMonthlyVolumeIoPsCostVariation(string value) : base(value)
    {
    }

    public static readonly EstimatedMonthlyVolumeIoPsCostVariation None = new("None");

    public static readonly EstimatedMonthlyVolumeIoPsCostVariation Low = new("Low");

    public static readonly EstimatedMonthlyVolumeIoPsCostVariation Medium = new("Medium");

    public static readonly EstimatedMonthlyVolumeIoPsCostVariation High = new("High");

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
