using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The current enrollment status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsComputeOptimizerOperationsApi>))]
public sealed class StatusAwsComputeOptimizerOperationsApi : OpenStringEnum<StatusAwsComputeOptimizerOperationsApi>
{
    private StatusAwsComputeOptimizerOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsComputeOptimizerOperationsApi Active = new("Active");

    public static readonly StatusAwsComputeOptimizerOperationsApi Inactive = new("Inactive");

    public static readonly StatusAwsComputeOptimizerOperationsApi Pending = new("Pending");

    public static readonly StatusAwsComputeOptimizerOperationsApi Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<TResult> onPending,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ when this == Pending => onPending(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action onPending, Action onFailed, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else if (this == Pending) onPending();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
