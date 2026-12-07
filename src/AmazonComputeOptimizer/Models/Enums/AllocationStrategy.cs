using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// Describes the allocation strategy that the EC2 Auto Scaling group uses. This field is only available for EC2 Auto Scaling groups with mixed instance types.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AllocationStrategy>))]
public sealed class AllocationStrategy : OpenStringEnum<AllocationStrategy>
{
    private AllocationStrategy(string value) : base(value)
    {
    }

    public static readonly AllocationStrategy Prioritized = new("Prioritized");

    public static readonly AllocationStrategy LowestPrice = new("LowestPrice");

    public TResult Match<TResult>(Func<TResult> onPrioritized,
        Func<TResult> onLowestPrice,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Prioritized => onPrioritized(),
            _ when this == LowestPrice => onLowestPrice(),
            _ => otherwise(Value)
        };

    public void Match(Action onPrioritized, Action onLowestPrice, Action<string> otherwise)
    {
        if (this == Prioritized) onPrioritized();
        else if (this == LowestPrice) onLowestPrice();
        else otherwise(Value);
    }
}
