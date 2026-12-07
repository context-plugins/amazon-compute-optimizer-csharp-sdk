using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The statistic of the projected utilization metric. The Compute Optimizer API, Command Line Interface (CLI), and SDKs return utilization metrics using only the Maximum statistic, which is the highest value observed during the specified period. The Compute Optimizer console displays graphs for some utilization metrics using the Average statistic, which is the value of Sum / SampleCount during the specified period. For more information, see Viewing resource recommendations in the Compute Optimizer User Guide. You can also get averaged utilization metric data for your resources using Amazon CloudW
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatisticEcsServiceProjectedUtilizationMetric>))]
public sealed class StatisticEcsServiceProjectedUtilizationMetric : OpenStringEnum<StatisticEcsServiceProjectedUtilizationMetric>
{
    private StatisticEcsServiceProjectedUtilizationMetric(string value) : base(value)
    {
    }

    public static readonly StatisticEcsServiceProjectedUtilizationMetric Maximum = new("Maximum");

    public static readonly StatisticEcsServiceProjectedUtilizationMetric Average = new("Average");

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
