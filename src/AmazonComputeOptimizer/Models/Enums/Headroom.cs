using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The headroom value in percentage used for the specified metric parameter. The following lists the valid values for CPU and memory utilization. CPU utilization: PERCENT_30 | PERCENT_20 | PERCENT_0 Memory utilization: PERCENT_30 | PERCENT_20 | PERCENT_10
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Headroom>))]
public sealed class Headroom : OpenStringEnum<Headroom>
{
    private Headroom(string value) : base(value)
    {
    }

    public static readonly Headroom Percent30 = new("PERCENT_30");

    public static readonly Headroom Percent20 = new("PERCENT_20");

    public static readonly Headroom Percent10 = new("PERCENT_10");

    public static readonly Headroom Percent0 = new("PERCENT_0");

    public TResult Match<TResult>(Func<TResult> onPercent30,
        Func<TResult> onPercent20,
        Func<TResult> onPercent10,
        Func<TResult> onPercent0,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Percent30 => onPercent30(),
            _ when this == Percent20 => onPercent20(),
            _ when this == Percent10 => onPercent10(),
            _ when this == Percent0 => onPercent0(),
            _ => otherwise(Value)
        };

    public void Match(Action onPercent30,
        Action onPercent20,
        Action onPercent10,
        Action onPercent0,
        Action<string> otherwise)
    {
        if (this == Percent30) onPercent30();
        else if (this == Percent20) onPercent20();
        else if (this == Percent10) onPercent10();
        else if (this == Percent0) onPercent0();
        else otherwise(Value);
    }
}
