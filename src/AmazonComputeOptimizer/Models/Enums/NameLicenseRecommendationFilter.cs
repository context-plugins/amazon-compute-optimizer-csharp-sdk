using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the filter. Specify Finding to return recommendations with a specific finding classification. Specify FindingReasonCode to return recommendations with a specific finding reason code. You can filter your license recommendations by tag:key and tag-key tags. A tag:key is a key and value combination of a tag assigned to your license recommendations. Use the tag key in the filter name and the tag value as the filter value. For example, to find all license recommendations that have a tag with the key of Owner and the value of TeamA, specify tag:Owner for the filter name and TeamA for the
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameLicenseRecommendationFilter>))]
public sealed class NameLicenseRecommendationFilter : OpenStringEnum<NameLicenseRecommendationFilter>
{
    private NameLicenseRecommendationFilter(string value) : base(value)
    {
    }

    public static readonly NameLicenseRecommendationFilter Finding = new("Finding");

    public static readonly NameLicenseRecommendationFilter FindingReasonCode = new("FindingReasonCode");

    public static readonly NameLicenseRecommendationFilter LicenseName = new("LicenseName");

    public TResult Match<TResult>(Func<TResult> onFinding,
        Func<TResult> onFindingReasonCode,
        Func<TResult> onLicenseName,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Finding => onFinding(),
            _ when this == FindingReasonCode => onFindingReasonCode(),
            _ when this == LicenseName => onLicenseName(),
            _ => otherwise(Value)
        };

    public void Match(Action onFinding, Action onFindingReasonCode, Action onLicenseName, Action<string> otherwise)
    {
        if (this == Finding) onFinding();
        else if (this == FindingReasonCode) onFindingReasonCode();
        else if (this == LicenseName) onLicenseName();
        else otherwise(Value);
    }
}
