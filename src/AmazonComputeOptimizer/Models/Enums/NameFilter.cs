using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the filter. Specify Finding to return recommendations with a specific finding classification. For example, Underprovisioned. Specify RecommendationSourceType to return recommendations of a specific resource type. For example, Ec2Instance. Specify FindingReasonCodes to return recommendations with a specific finding reason code. For example, CPUUnderprovisioned. Specify InferredWorkloadTypes to return recommendations of a specific inferred workload. For example, Redis. You can filter your EC2 instance recommendations by tag:key and tag-key tags. A tag:key is a key and value combinati
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameFilter>))]
public sealed class NameFilter : OpenStringEnum<NameFilter>
{
    private NameFilter(string value) : base(value)
    {
    }

    public static readonly NameFilter Finding = new("Finding");

    public static readonly NameFilter FindingReasonCodes = new("FindingReasonCodes");

    public static readonly NameFilter RecommendationSourceType = new("RecommendationSourceType");

    public static readonly NameFilter InferredWorkloadTypes = new("InferredWorkloadTypes");

    public TResult Match<TResult>(Func<TResult> onFinding,
        Func<TResult> onFindingReasonCodes,
        Func<TResult> onRecommendationSourceType,
        Func<TResult> onInferredWorkloadTypes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Finding => onFinding(),
            _ when this == FindingReasonCodes => onFindingReasonCodes(),
            _ when this == RecommendationSourceType => onRecommendationSourceType(),
            _ when this == InferredWorkloadTypes => onInferredWorkloadTypes(),
            _ => otherwise(Value)
        };

    public void Match(Action onFinding,
        Action onFindingReasonCodes,
        Action onRecommendationSourceType,
        Action onInferredWorkloadTypes,
        Action<string> otherwise)
    {
        if (this == Finding) onFinding();
        else if (this == FindingReasonCodes) onFindingReasonCodes();
        else if (this == RecommendationSourceType) onRecommendationSourceType();
        else if (this == InferredWorkloadTypes) onInferredWorkloadTypes();
        else otherwise(Value);
    }
}
