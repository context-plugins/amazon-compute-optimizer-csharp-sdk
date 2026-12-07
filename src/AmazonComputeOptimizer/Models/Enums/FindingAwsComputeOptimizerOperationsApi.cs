using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The finding classification of an idle resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FindingAwsComputeOptimizerOperationsApi>))]
public sealed class FindingAwsComputeOptimizerOperationsApi : OpenStringEnum<FindingAwsComputeOptimizerOperationsApi>
{
    private FindingAwsComputeOptimizerOperationsApi(string value) : base(value)
    {
    }

    public static readonly FindingAwsComputeOptimizerOperationsApi Idle = new("Idle");

    public static readonly FindingAwsComputeOptimizerOperationsApi Unattached = new("Unattached");

    public static readonly FindingAwsComputeOptimizerOperationsApi Unused = new("Unused");

    public TResult Match<TResult>(Func<TResult> onIdle,
        Func<TResult> onUnattached,
        Func<TResult> onUnused,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Idle => onIdle(),
            _ when this == Unattached => onUnattached(),
            _ when this == Unused => onUnused(),
            _ => otherwise(Value)
        };

    public void Match(Action onIdle, Action onUnattached, Action onUnused, Action<string> otherwise)
    {
        if (this == Idle) onIdle();
        else if (this == Unattached) onUnattached();
        else if (this == Unused) onUnused();
        else otherwise(Value);
    }
}
