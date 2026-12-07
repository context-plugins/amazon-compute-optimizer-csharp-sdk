using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// This indicates if the DB instance is idle or not.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IdleAwsComputeOptimizerOperationsApi>))]
public sealed class IdleAwsComputeOptimizerOperationsApi : OpenStringEnum<IdleAwsComputeOptimizerOperationsApi>
{
    private IdleAwsComputeOptimizerOperationsApi(string value) : base(value)
    {
    }

    public static readonly IdleAwsComputeOptimizerOperationsApi True = new("True");

    public static readonly IdleAwsComputeOptimizerOperationsApi False = new("False");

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
