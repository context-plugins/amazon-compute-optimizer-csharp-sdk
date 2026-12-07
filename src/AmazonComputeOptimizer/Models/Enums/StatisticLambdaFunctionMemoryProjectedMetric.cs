using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The statistic of the projected utilization metric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatisticLambdaFunctionMemoryProjectedMetric>))]
public sealed class StatisticLambdaFunctionMemoryProjectedMetric : OpenStringEnum<StatisticLambdaFunctionMemoryProjectedMetric>
{
    private StatisticLambdaFunctionMemoryProjectedMetric(string value) : base(value)
    {
    }

    public static readonly StatisticLambdaFunctionMemoryProjectedMetric LowerBound = new("LowerBound");

    public static readonly StatisticLambdaFunctionMemoryProjectedMetric UpperBound = new("UpperBound");

    public static readonly StatisticLambdaFunctionMemoryProjectedMetric Expected = new("Expected");

    public TResult Match<TResult>(Func<TResult> onLowerBound,
        Func<TResult> onUpperBound,
        Func<TResult> onExpected,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LowerBound => onLowerBound(),
            _ when this == UpperBound => onUpperBound(),
            _ when this == Expected => onExpected(),
            _ => otherwise(Value)
        };

    public void Match(Action onLowerBound, Action onUpperBound, Action onExpected, Action<string> otherwise)
    {
        if (this == LowerBound) onLowerBound();
        else if (this == UpperBound) onUpperBound();
        else if (this == Expected) onExpected();
        else otherwise(Value);
    }
}
