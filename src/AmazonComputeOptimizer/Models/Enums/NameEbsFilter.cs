using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the filter. Specify Finding to return recommendations with a specific finding classification (for example, NotOptimized). You can filter your Amazon EBS volume recommendations by tag:key and tag-key tags. A tag:key is a key and value combination of a tag assigned to your Amazon EBS volume recommendations. Use the tag key in the filter name and the tag value as the filter value. For example, to find all Amazon EBS volume recommendations that have a tag with the key of Owner and the value of TeamA, specify tag:Owner for the filter name and TeamA for the filter value. A tag-key is the
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameEbsFilter>))]
public sealed class NameEbsFilter : OpenStringEnum<NameEbsFilter>
{
    private NameEbsFilter(string value) : base(value)
    {
    }

    public static readonly NameEbsFilter Finding = new("Finding");

    public TResult Match<TResult>(Func<TResult> onFinding, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Finding => onFinding(),
            _ => otherwise(Value)
        };

    public void Match(Action onFinding, Action<string> otherwise)
    {
        if (this == Finding) onFinding();
        else otherwise(Value);
    }
}
