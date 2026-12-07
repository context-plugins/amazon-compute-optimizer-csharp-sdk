using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FindingReasonCode>))]
public sealed class FindingReasonCode : OpenStringEnum<FindingReasonCode>
{
    private FindingReasonCode(string value) : base(value)
    {
    }

    public static readonly FindingReasonCode MemoryOverprovisioned = new("MemoryOverprovisioned");

    public static readonly FindingReasonCode MemoryUnderprovisioned = new("MemoryUnderprovisioned");

    public static readonly FindingReasonCode CpuOverprovisioned = new("CPUOverprovisioned");

    public static readonly FindingReasonCode CpuUnderprovisioned = new("CPUUnderprovisioned");

    public TResult Match<TResult>(Func<TResult> onMemoryOverprovisioned,
        Func<TResult> onMemoryUnderprovisioned,
        Func<TResult> onCpuOverprovisioned,
        Func<TResult> onCpuUnderprovisioned,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MemoryOverprovisioned => onMemoryOverprovisioned(),
            _ when this == MemoryUnderprovisioned => onMemoryUnderprovisioned(),
            _ when this == CpuOverprovisioned => onCpuOverprovisioned(),
            _ when this == CpuUnderprovisioned => onCpuUnderprovisioned(),
            _ => otherwise(Value)
        };

    public void Match(Action onMemoryOverprovisioned,
        Action onMemoryUnderprovisioned,
        Action onCpuOverprovisioned,
        Action onCpuUnderprovisioned,
        Action<string> otherwise)
    {
        if (this == MemoryOverprovisioned) onMemoryOverprovisioned();
        else if (this == MemoryUnderprovisioned) onMemoryUnderprovisioned();
        else if (this == CpuOverprovisioned) onCpuOverprovisioned();
        else if (this == CpuUnderprovisioned) onCpuUnderprovisioned();
        else otherwise(Value);
    }
}
