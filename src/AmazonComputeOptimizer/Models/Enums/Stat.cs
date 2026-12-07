using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The statistic of the projected metrics.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Stat>))]
public sealed class Stat : OpenStringEnum<Stat>
{
    private Stat(string value) : base(value)
    {
    }

    public static readonly Stat Maximum = new("Maximum");

    public static readonly Stat Average = new("Average");

    public TResult Match<TResult>(Func<TResult> onMaximum, Func<TResult> onAverage, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Maximum => onMaximum(),
            _ when this == Average => onAverage(),
            _ => otherwise(Value)
        };

    public void Match(Action onMaximum, Action onAverage, Action<string> otherwise)
    {
        if (this == Maximum) onMaximum();
        else if (this == Average) onAverage();
        else otherwise(Value);
    }
}
