using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the projected utilization metric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameLambdaFunctionMemoryProjectedMetric>))]
public sealed class NameLambdaFunctionMemoryProjectedMetric : OpenStringEnum<NameLambdaFunctionMemoryProjectedMetric>
{
    private NameLambdaFunctionMemoryProjectedMetric(string value) : base(value)
    {
    }

    public static readonly NameLambdaFunctionMemoryProjectedMetric Duration = new("Duration");

    public TResult Match<TResult>(Func<TResult> onDuration, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Duration => onDuration(),
            _ => otherwise(Value)
        };

    public void Match(Action onDuration, Action<string> otherwise)
    {
        if (this == Duration) onDuration();
        else otherwise(Value);
    }
}
