using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the utilization metric. The following utilization metrics are available: Cpu — The amount of CPU capacity that's used in the service. Memory — The amount of memory that's used in the service.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameEcsServiceUtilizationMetric>))]
public sealed class NameEcsServiceUtilizationMetric : OpenStringEnum<NameEcsServiceUtilizationMetric>
{
    private NameEcsServiceUtilizationMetric(string value) : base(value)
    {
    }

    public static readonly NameEcsServiceUtilizationMetric Cpu = new("Cpu");

    public static readonly NameEcsServiceUtilizationMetric Memory = new("Memory");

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
