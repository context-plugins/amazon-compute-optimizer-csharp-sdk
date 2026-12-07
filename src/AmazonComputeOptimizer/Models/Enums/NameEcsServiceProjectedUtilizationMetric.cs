using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the projected utilization metric. The following utilization metrics are available: Cpu — The percentage of allocated compute units that are currently in use on the service tasks. Memory — The percentage of memory that's currently in use on the service tasks.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameEcsServiceProjectedUtilizationMetric>))]
public sealed class NameEcsServiceProjectedUtilizationMetric : OpenStringEnum<NameEcsServiceProjectedUtilizationMetric>
{
    private NameEcsServiceProjectedUtilizationMetric(string value) : base(value)
    {
    }

    public static readonly NameEcsServiceProjectedUtilizationMetric Cpu = new("Cpu");

    public static readonly NameEcsServiceProjectedUtilizationMetric Memory = new("Memory");

    public TResult Match<TResult>(Func<TResult> onCpu, Func<TResult> onMemory, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cpu => onCpu(),
            _ when this == Memory => onMemory(),
            _ => otherwise(Value)
        };

    public void Match(Action onCpu, Action onMemory, Action<string> otherwise)
    {
        if (this == Cpu) onCpu();
        else if (this == Memory) onMemory();
        else otherwise(Value);
    }
}
