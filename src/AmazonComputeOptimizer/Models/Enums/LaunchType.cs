using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The launch type the Amazon ECS service is using. Compute Optimizer only supports the Fargate launch type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LaunchType>))]
public sealed class LaunchType : OpenStringEnum<LaunchType>
{
    private LaunchType(string value) : base(value)
    {
    }

    public static readonly LaunchType Ec2 = new("EC2");

    public static readonly LaunchType Fargate = new("Fargate");

    public TResult Match<TResult>(Func<TResult> onEc2, Func<TResult> onFargate, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2 => onEc2(),
            _ when this == Fargate => onFargate(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2, Action onFargate, Action<string> otherwise)
    {
        if (this == Ec2) onEc2();
        else if (this == Fargate) onFargate();
        else otherwise(Value);
    }
}
