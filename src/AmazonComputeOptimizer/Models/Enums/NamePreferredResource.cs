using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The type of preferred resource to customize. Compute Optimizer only supports the customization of Ec2InstanceTypes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NamePreferredResource>))]
public sealed class NamePreferredResource : OpenStringEnum<NamePreferredResource>
{
    private NamePreferredResource(string value) : base(value)
    {
    }

    public static readonly NamePreferredResource Ec2InstanceTypes = new("Ec2InstanceTypes");

    public TResult Match<TResult>(Func<TResult> onEc2InstanceTypes, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2InstanceTypes => onEc2InstanceTypes(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2InstanceTypes, Action<string> otherwise)
    {
        if (this == Ec2InstanceTypes) onEc2InstanceTypes();
        else otherwise(Value);
    }
}
