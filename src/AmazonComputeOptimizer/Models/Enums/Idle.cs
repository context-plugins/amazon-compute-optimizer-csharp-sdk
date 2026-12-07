using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// Describes if an Amazon EC2 instance is idle.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Idle>))]
public sealed class Idle : OpenStringEnum<Idle>
{
    private Idle(string value) : base(value)
    {
    }

    public static readonly Idle True = new("True");

    public static readonly Idle False = new("False");

    public TResult Match<TResult>(Func<TResult> onTrue, Func<TResult> onFalse, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == True => onTrue(),
            _ when this == False => onFalse(),
            _ => otherwise(Value)
        };

    public void Match(Action onTrue, Action onFalse, Action<string> otherwise)
    {
        if (this == True) onTrue();
        else if (this == False) onFalse();
        else otherwise(Value);
    }
}
