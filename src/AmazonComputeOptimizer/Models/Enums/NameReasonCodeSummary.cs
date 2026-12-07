using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the finding reason code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameReasonCodeSummary>))]
public sealed class NameReasonCodeSummary : OpenStringEnum<NameReasonCodeSummary>
{
    private NameReasonCodeSummary(string value) : base(value)
    {
    }

    public static readonly NameReasonCodeSummary MemoryOverprovisioned = new("MemoryOverprovisioned");

    public static readonly NameReasonCodeSummary MemoryUnderprovisioned = new("MemoryUnderprovisioned");

    public TResult Match<TResult>(Func<TResult> onMemoryOverprovisioned,
        Func<TResult> onMemoryUnderprovisioned,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MemoryOverprovisioned => onMemoryOverprovisioned(),
            _ when this == MemoryUnderprovisioned => onMemoryUnderprovisioned(),
            _ => otherwise(Value)
        };

    public void Match(Action onMemoryOverprovisioned, Action onMemoryUnderprovisioned, Action<string> otherwise)
    {
        if (this == MemoryOverprovisioned) onMemoryOverprovisioned();
        else if (this == MemoryUnderprovisioned) onMemoryUnderprovisioned();
        else otherwise(Value);
    }
}
