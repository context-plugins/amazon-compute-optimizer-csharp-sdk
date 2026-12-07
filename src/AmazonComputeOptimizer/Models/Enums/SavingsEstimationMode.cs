using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The mode used to calculate savings, either BeforeDiscount or AfterDiscount.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SavingsEstimationMode>))]
public sealed class SavingsEstimationMode : OpenStringEnum<SavingsEstimationMode>
{
    private SavingsEstimationMode(string value) : base(value)
    {
    }

    public static readonly SavingsEstimationMode BeforeDiscount = new("BeforeDiscount");

    public static readonly SavingsEstimationMode AfterDiscount = new("AfterDiscount");

    public TResult Match<TResult>(Func<TResult> onBeforeDiscount,
        Func<TResult> onAfterDiscount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BeforeDiscount => onBeforeDiscount(),
            _ when this == AfterDiscount => onAfterDiscount(),
            _ => otherwise(Value)
        };

    public void Match(Action onBeforeDiscount, Action onAfterDiscount, Action<string> otherwise)
    {
        if (this == BeforeDiscount) onBeforeDiscount();
        else if (this == AfterDiscount) onAfterDiscount();
        else otherwise(Value);
    }
}
