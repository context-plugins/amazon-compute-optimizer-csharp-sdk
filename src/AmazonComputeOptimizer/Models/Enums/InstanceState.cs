using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The state of the instance when the recommendation was generated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceState>))]
public sealed class InstanceState : OpenStringEnum<InstanceState>
{
    private InstanceState(string value) : base(value)
    {
    }

    public static readonly InstanceState Pending = new("pending");

    public static readonly InstanceState Running = new("running");

    public static readonly InstanceState ShuttingDown = new("shutting-down");

    public static readonly InstanceState Terminated = new("terminated");

    public static readonly InstanceState Stopping = new("stopping");

    public static readonly InstanceState Stopped = new("stopped");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onRunning,
        Func<TResult> onShuttingDown,
        Func<TResult> onTerminated,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Running => onRunning(),
            _ when this == ShuttingDown => onShuttingDown(),
            _ when this == Terminated => onTerminated(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onRunning,
        Action onShuttingDown,
        Action onTerminated,
        Action onStopping,
        Action onStopped,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Running) onRunning();
        else if (this == ShuttingDown) onShuttingDown();
        else if (this == Terminated) onTerminated();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
