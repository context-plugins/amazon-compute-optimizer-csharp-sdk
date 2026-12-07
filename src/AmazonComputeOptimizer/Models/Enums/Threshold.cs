using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The threshold value used for the specified metric parameter. You can only specify the threshold value for CPU utilization.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Threshold>))]
public sealed class Threshold : OpenStringEnum<Threshold>
{
    private Threshold(string value) : base(value)
    {
    }

    public static readonly Threshold P90 = new("P90");

    public static readonly Threshold P95 = new("P95");

    public static readonly Threshold P995 = new("P99_5");

    public TResult Match<TResult>(Func<TResult> onP90,
        Func<TResult> onP95,
        Func<TResult> onP995,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == P90 => onP90(),
            _ when this == P95 => onP95(),
            _ when this == P995 => onP995(),
            _ => otherwise(Value)
        };

    public void Match(Action onP90, Action onP95, Action onP995, Action<string> otherwise)
    {
        if (this == P90) onP90();
        else if (this == P95) onP95();
        else if (this == P995) onP995();
        else otherwise(Value);
    }
}
