using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the filter. Specify Finding to return recommendations with a specific finding classification (for example, NotOptimized). Specify FindingReasonCode to return recommendations with a specific finding reason code (for example, MemoryUnderprovisioned). You can filter your Lambda function recommendations by tag:key and tag-key tags. A tag:key is a key and value combination of a tag assigned to your Lambda function recommendations. Use the tag key in the filter name and the tag value as the filter value. For example, to find all Lambda function recommendations that have a tag with the ke
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameLambdaFunctionRecommendationFilter>))]
public sealed class NameLambdaFunctionRecommendationFilter : OpenStringEnum<NameLambdaFunctionRecommendationFilter>
{
    private NameLambdaFunctionRecommendationFilter(string value) : base(value)
    {
    }

    public static readonly NameLambdaFunctionRecommendationFilter Finding = new("Finding");

    public static readonly NameLambdaFunctionRecommendationFilter FindingReasonCode = new("FindingReasonCode");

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
