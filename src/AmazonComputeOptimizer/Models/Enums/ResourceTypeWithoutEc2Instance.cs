using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The type of resource being evaluated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeWithoutEc2Instance>))]
public sealed class ResourceTypeWithoutEc2Instance : OpenStringEnum<ResourceTypeWithoutEc2Instance>
{
    private ResourceTypeWithoutEc2Instance(string value) : base(value)
    {
    }

    public static readonly ResourceTypeWithoutEc2Instance EbsVolume = new("EbsVolume");

    public TResult Match<TResult>(Func<TResult> onEbsVolume, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EbsVolume => onEbsVolume(),
            _ => otherwise(Value)
        };

    public void Match(Action onEbsVolume, Action<string> otherwise)
    {
        if (this == EbsVolume) onEbsVolume();
        else otherwise(Value);
    }
}
