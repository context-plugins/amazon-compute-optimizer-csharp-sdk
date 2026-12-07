using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The currency of the estimated monthly savings.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Currency>))]
public sealed class Currency : OpenStringEnum<Currency>
{
    private Currency(string value) : base(value)
    {
    }

    public static readonly Currency Usd = new("USD");

    public static readonly Currency Cny = new("CNY");

    public TResult Match<TResult>(Func<TResult> onUsd, Func<TResult> onCny, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Usd => onUsd(),
            _ when this == Cny => onCny(),
            _ => otherwise(Value)
        };

    public void Match(Action onUsd, Action onCny, Action<string> otherwise)
    {
        if (this == Usd) onUsd();
        else if (this == Cny) onCny();
        else otherwise(Value);
    }
}
