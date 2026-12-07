using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the filter. Specify Finding to return recommendations with a specific finding classification. You can filter your DB instance recommendations by tag:key and tag-key tags. A tag:key is a key and value combination of a tag assigned to your DB instance recommendations. Use the tag key in the filter name and the tag value as the filter value. For example, to find all DB instance recommendations that have a tag with the key of Owner and the value of TeamA, specify tag:Owner for the filter name and TeamA for the filter value. A tag-key is the key of a tag assigned to your DB instance rec
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameRdsdbRecommendationFilter>))]
public sealed class NameRdsdbRecommendationFilter : OpenStringEnum<NameRdsdbRecommendationFilter>
{
    private NameRdsdbRecommendationFilter(string value) : base(value)
    {
    }

    public static readonly NameRdsdbRecommendationFilter InstanceFinding = new("InstanceFinding");

    public static readonly NameRdsdbRecommendationFilter InstanceFindingReasonCode = new("InstanceFindingReasonCode");

    public static readonly NameRdsdbRecommendationFilter StorageFinding = new("StorageFinding");

    public static readonly NameRdsdbRecommendationFilter StorageFindingReasonCode = new("StorageFindingReasonCode");

    public static readonly NameRdsdbRecommendationFilter Idle = new("Idle");

    public TResult Match<TResult>(Func<TResult> onInstanceFinding,
        Func<TResult> onInstanceFindingReasonCode,
        Func<TResult> onStorageFinding,
        Func<TResult> onStorageFindingReasonCode,
        Func<TResult> onIdle,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InstanceFinding => onInstanceFinding(),
            _ when this == InstanceFindingReasonCode => onInstanceFindingReasonCode(),
            _ when this == StorageFinding => onStorageFinding(),
            _ when this == StorageFindingReasonCode => onStorageFindingReasonCode(),
            _ when this == Idle => onIdle(),
            _ => otherwise(Value)
        };

    public void Match(Action onInstanceFinding,
        Action onInstanceFindingReasonCode,
        Action onStorageFinding,
        Action onStorageFindingReasonCode,
        Action onIdle,
        Action<string> otherwise)
    {
        if (this == InstanceFinding) onInstanceFinding();
        else if (this == InstanceFindingReasonCode) onInstanceFindingReasonCode();
        else if (this == StorageFinding) onStorageFinding();
        else if (this == StorageFindingReasonCode) onStorageFindingReasonCode();
        else if (this == Idle) onIdle();
        else otherwise(Value);
    }
}
