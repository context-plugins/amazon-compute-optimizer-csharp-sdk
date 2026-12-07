using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The type of resource affected by the automation event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceType>))]
public sealed class ResourceType : OpenStringEnum<ResourceType>
{
    private ResourceType(string value) : base(value)
    {
    }

    public static readonly ResourceType EbsVolume = new("EbsVolume");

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
