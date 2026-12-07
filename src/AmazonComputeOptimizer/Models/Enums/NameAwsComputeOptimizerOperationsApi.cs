using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the filter. Specify Finding to return recommendations with a specific finding classification. You can filter your idle resource recommendations by tag:key and tag-key tags. A tag:key is a key and value combination of a tag assigned to your idle resource recommendations. Use the tag key in the filter name and the tag value as the filter value. For example, to find all idle resource service recommendations that have a tag with the key of Owner and the value of TeamA, specify tag:Owner for the filter name and TeamA for the filter value. A tag-key is the key of a tag assigned to your i
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameAwsComputeOptimizerOperationsApi>))]
public sealed class NameAwsComputeOptimizerOperationsApi : OpenStringEnum<NameAwsComputeOptimizerOperationsApi>
{
    private NameAwsComputeOptimizerOperationsApi(string value) : base(value)
    {
    }

    public static readonly NameAwsComputeOptimizerOperationsApi Finding = new("Finding");

    public static readonly NameAwsComputeOptimizerOperationsApi ResourceType = new("ResourceType");

    public TResult Match<TResult>(Func<TResult> onFinding,
        Func<TResult> onResourceType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Finding => onFinding(),
            _ when this == ResourceType => onResourceType(),
            _ => otherwise(Value)
        };

    public void Match(Action onFinding, Action onResourceType, Action<string> otherwise)
    {
        if (this == Finding) onFinding();
        else if (this == ResourceType) onResourceType();
        else otherwise(Value);
    }
}
