using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the filter. Specify Finding to return recommendations with a specific finding classification. Specify FindingReasonCode to return recommendations with a specific finding reason code. You can filter your Amazon ECS service recommendations by tag:key and tag-key tags. A tag:key is a key and value combination of a tag assigned to your Amazon ECS service recommendations. Use the tag key in the filter name and the tag value as the filter value. For example, to find all Amazon ECS service recommendations that have a tag with the key of Owner and the value of TeamA, specify tag:Owner for
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameEcsServiceRecommendationFilter>))]
public sealed class NameEcsServiceRecommendationFilter : OpenStringEnum<NameEcsServiceRecommendationFilter>
{
    private NameEcsServiceRecommendationFilter(string value) : base(value)
    {
    }

    public static readonly NameEcsServiceRecommendationFilter Finding = new("Finding");

    public static readonly NameEcsServiceRecommendationFilter FindingReasonCode = new("FindingReasonCode");

    public TResult Match<TResult>(Func<TResult> onFinding,
        Func<TResult> onFindingReasonCode,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Finding => onFinding(),
            _ when this == FindingReasonCode => onFindingReasonCode(),
            _ => otherwise(Value)
        };

    public void Match(Action onFinding, Action onFindingReasonCode, Action<string> otherwise)
    {
        if (this == Finding) onFinding();
        else if (this == FindingReasonCode) onFindingReasonCode();
        else otherwise(Value);
    }
}
