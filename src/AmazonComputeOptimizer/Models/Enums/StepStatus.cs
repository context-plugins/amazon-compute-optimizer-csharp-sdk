using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The current status of the step.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StepStatus>))]
public sealed class StepStatus : OpenStringEnum<StepStatus>
{
    private StepStatus(string value) : base(value)
    {
    }

    public static readonly StepStatus Ready = new("Ready");

    public static readonly StepStatus InProgress = new("InProgress");

    public static readonly StepStatus Complete = new("Complete");

    public static readonly StepStatus Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onReady,
        Func<TResult> onInProgress,
        Func<TResult> onComplete,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ready => onReady(),
            _ when this == InProgress => onInProgress(),
            _ when this == Complete => onComplete(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onReady, Action onInProgress, Action onComplete, Action onFailed, Action<string> otherwise)
    {
        if (this == Ready) onReady();
        else if (this == InProgress) onInProgress();
        else if (this == Complete) onComplete();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
