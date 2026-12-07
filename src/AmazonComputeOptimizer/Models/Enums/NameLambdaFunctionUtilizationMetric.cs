using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the utilization metric. The following utilization metrics are available: Duration - The amount of time that your function code spends processing an event. Memory - The amount of memory used per invocation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameLambdaFunctionUtilizationMetric>))]
public sealed class NameLambdaFunctionUtilizationMetric : OpenStringEnum<NameLambdaFunctionUtilizationMetric>
{
    private NameLambdaFunctionUtilizationMetric(string value) : base(value)
    {
    }

    public static readonly NameLambdaFunctionUtilizationMetric Duration = new("Duration");

    public static readonly NameLambdaFunctionUtilizationMetric Memory = new("Memory");

    public TResult Match<TResult>(Func<TResult> onDuration, Func<TResult> onMemory, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Duration => onDuration(),
            _ when this == Memory => onMemory(),
            _ => otherwise(Value)
        };

    public void Match(Action onDuration, Action onMemory, Action<string> otherwise)
    {
        if (this == Duration) onDuration();
        else if (this == Memory) onMemory();
        else otherwise(Value);
    }
}
