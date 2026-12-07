using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The account enrollment status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsComputeOptimizerAwsComputeOptimizerApi>))]
public sealed class StatusAwsComputeOptimizerAwsComputeOptimizerApi : OpenStringEnum<StatusAwsComputeOptimizerAwsComputeOptimizerApi>
{
    private StatusAwsComputeOptimizerAwsComputeOptimizerApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsComputeOptimizerAwsComputeOptimizerApi Active = new("Active");

    public static readonly StatusAwsComputeOptimizerAwsComputeOptimizerApi Inactive = new("Inactive");

    public static readonly StatusAwsComputeOptimizerAwsComputeOptimizerApi Pending = new("Pending");

    public static readonly StatusAwsComputeOptimizerAwsComputeOptimizerApi Failed = new("Failed");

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
