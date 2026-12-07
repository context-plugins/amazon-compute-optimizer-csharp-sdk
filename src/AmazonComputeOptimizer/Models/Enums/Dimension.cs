using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The dimension values to sort the recommendations.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Dimension>))]
public sealed class Dimension : OpenStringEnum<Dimension>
{
    private Dimension(string value) : base(value)
    {
    }

    public static readonly Dimension SavingsValue = new("SavingsValue");

    public static readonly Dimension SavingsValueAfterDiscount = new("SavingsValueAfterDiscount");

    public TResult Match<TResult>(Func<TResult> onSavingsValue,
        Func<TResult> onSavingsValueAfterDiscount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SavingsValue => onSavingsValue(),
            _ when this == SavingsValueAfterDiscount => onSavingsValueAfterDiscount(),
            _ => otherwise(Value)
        };

    public void Match(Action onSavingsValue, Action onSavingsValueAfterDiscount, Action<string> otherwise)
    {
        if (this == SavingsValue) onSavingsValue();
        else if (this == SavingsValueAfterDiscount) onSavingsValueAfterDiscount();
        else otherwise(Value);
    }
}
