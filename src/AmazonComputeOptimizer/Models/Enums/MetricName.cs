using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the resource utilization metric name to customize.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MetricName>))]
public sealed class MetricName : OpenStringEnum<MetricName>
{
    private MetricName(string value) : base(value)
    {
    }

    public static readonly MetricName CpuUtilization = new("CpuUtilization");

    public static readonly MetricName MemoryUtilization = new("MemoryUtilization");

    public TResult Match<TResult>(Func<TResult> onCpuUtilization,
        Func<TResult> onMemoryUtilization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CpuUtilization => onCpuUtilization(),
            _ when this == MemoryUtilization => onMemoryUtilization(),
            _ => otherwise(Value)
        };

    public void Match(Action onCpuUtilization, Action onMemoryUtilization, Action<string> otherwise)
    {
        if (this == CpuUtilization) onCpuUtilization();
        else if (this == MemoryUtilization) onMemoryUtilization();
        else otherwise(Value);
    }
}
