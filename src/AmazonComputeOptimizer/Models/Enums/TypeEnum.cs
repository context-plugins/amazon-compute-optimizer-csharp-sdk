using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// Describes whether the EC2 Auto Scaling group has a single instance type or a mixed instance type configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum SingleInstanceType = new("SingleInstanceType");

    public static readonly TypeEnum MixedInstanceTypes = new("MixedInstanceTypes");

    public TResult Match<TResult>(Func<TResult> onSingleInstanceType,
        Func<TResult> onMixedInstanceTypes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SingleInstanceType => onSingleInstanceType(),
            _ when this == MixedInstanceTypes => onMixedInstanceTypes(),
            _ => otherwise(Value)
        };

    public void Match(Action onSingleInstanceType, Action onMixedInstanceTypes, Action<string> otherwise)
    {
        if (this == SingleInstanceType) onSingleInstanceType();
        else if (this == MixedInstanceTypes) onMixedInstanceTypes();
        else otherwise(Value);
    }
}
