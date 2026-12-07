using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The statistic of the utilization metric. The Compute Optimizer API, Command Line Interface (CLI), and SDKs return utilization metrics using only the Maximum statistic, which is the highest value observed during the specified period. The Compute Optimizer console displays graphs for some utilization metrics using the Average statistic, which is the value of Sum / SampleCount during the specified period. For more information, see Viewing resource recommendations in the Compute Optimizer User Guide. You can also get averaged utilization metric data for your resources using Amazon CloudWatch. For
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatisticRdsdbUtilizationMetric>))]
public sealed class StatisticRdsdbUtilizationMetric : OpenStringEnum<StatisticRdsdbUtilizationMetric>
{
    private StatisticRdsdbUtilizationMetric(string value) : base(value)
    {
    }

    public static readonly StatisticRdsdbUtilizationMetric Maximum = new("Maximum");

    public static readonly StatisticRdsdbUtilizationMetric Minimum = new("Minimum");

    public static readonly StatisticRdsdbUtilizationMetric Average = new("Average");

    public TResult Match<TResult>(Func<TResult> onMaximum,
        Func<TResult> onMinimum,
        Func<TResult> onAverage,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Maximum => onMaximum(),
            _ when this == Minimum => onMinimum(),
            _ when this == Average => onAverage(),
            _ => otherwise(Value)
        };

    public void Match(Action onMaximum, Action onMinimum, Action onAverage, Action<string> otherwise)
    {
        if (this == Maximum) onMaximum();
        else if (this == Minimum) onMinimum();
        else if (this == Average) onAverage();
        else otherwise(Value);
    }
}
