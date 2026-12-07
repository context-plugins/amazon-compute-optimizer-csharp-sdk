using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The current status of the automation event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventStatus>))]
public sealed class EventStatus : OpenStringEnum<EventStatus>
{
    private EventStatus(string value) : base(value)
    {
    }

    public static readonly EventStatus Ready = new("Ready");

    public static readonly EventStatus InProgress = new("InProgress");

    public static readonly EventStatus Complete = new("Complete");

    public static readonly EventStatus Failed = new("Failed");

    public static readonly EventStatus Cancelled = new("Cancelled");

    public static readonly EventStatus RollbackReady = new("RollbackReady");

    public static readonly EventStatus RollbackInProgress = new("RollbackInProgress");

    public static readonly EventStatus RollbackComplete = new("RollbackComplete");

    public static readonly EventStatus RollbackFailed = new("RollbackFailed");

    public TResult Match<TResult>(Func<TResult> onReady,
        Func<TResult> onInProgress,
        Func<TResult> onComplete,
        Func<TResult> onFailed,
        Func<TResult> onCancelled,
        Func<TResult> onRollbackReady,
        Func<TResult> onRollbackInProgress,
        Func<TResult> onRollbackComplete,
        Func<TResult> onRollbackFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ready => onReady(),
            _ when this == InProgress => onInProgress(),
            _ when this == Complete => onComplete(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelled => onCancelled(),
            _ when this == RollbackReady => onRollbackReady(),
            _ when this == RollbackInProgress => onRollbackInProgress(),
            _ when this == RollbackComplete => onRollbackComplete(),
            _ when this == RollbackFailed => onRollbackFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onReady,
        Action onInProgress,
        Action onComplete,
        Action onFailed,
        Action onCancelled,
        Action onRollbackReady,
        Action onRollbackInProgress,
        Action onRollbackComplete,
        Action onRollbackFailed,
        Action<string> otherwise)
    {
        if (this == Ready) onReady();
        else if (this == InProgress) onInProgress();
        else if (this == Complete) onComplete();
        else if (this == Failed) onFailed();
        else if (this == Cancelled) onCancelled();
        else if (this == RollbackReady) onRollbackReady();
        else if (this == RollbackInProgress) onRollbackInProgress();
        else if (this == RollbackComplete) onRollbackComplete();
        else if (this == RollbackFailed) onRollbackFailed();
        else otherwise(Value);
    }
}
