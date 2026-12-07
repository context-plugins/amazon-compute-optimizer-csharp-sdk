using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the filter. Specify ResourceType to return export jobs of a specific resource type (for example, Ec2Instance). Specify JobStatus to return export jobs with a specific status (e.g, Complete).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameJobFilter>))]
public sealed class NameJobFilter : OpenStringEnum<NameJobFilter>
{
    private NameJobFilter(string value) : base(value)
    {
    }

    public static readonly NameJobFilter ResourceType = new("ResourceType");

    public static readonly NameJobFilter JobStatus = new("JobStatus");

    public TResult Match<TResult>(Func<TResult> onResourceType,
        Func<TResult> onJobStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ResourceType => onResourceType(),
            _ when this == JobStatus => onJobStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onResourceType, Action onJobStatus, Action<string> otherwise)
    {
        if (this == ResourceType) onResourceType();
        else if (this == JobStatus) onJobStatus();
        else otherwise(Value);
    }
}
