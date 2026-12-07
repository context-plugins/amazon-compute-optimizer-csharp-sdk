using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the finding group for the idle resources.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameIdleSummary>))]
public sealed class NameIdleSummary : OpenStringEnum<NameIdleSummary>
{
    private NameIdleSummary(string value) : base(value)
    {
    }

    public static readonly NameIdleSummary Idle = new("Idle");

    public static readonly NameIdleSummary Unattached = new("Unattached");

    public static readonly NameIdleSummary Unused = new("Unused");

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
