using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The type of action being recommended.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RecommendedActionTypeRecommendedAction>))]
public sealed class RecommendedActionTypeRecommendedAction : OpenStringEnum<RecommendedActionTypeRecommendedAction>
{
    private RecommendedActionTypeRecommendedAction(string value) : base(value)
    {
    }

    public static readonly RecommendedActionTypeRecommendedAction SnapshotAndDeleteUnattachedEbsVolume = new(
        "SnapshotAndDeleteUnattachedEbsVolume");

    public static readonly RecommendedActionTypeRecommendedAction UpgradeEbsVolumeType = new("UpgradeEbsVolumeType");

    public TResult Match<TResult>(Func<TResult> onSnapshotAndDeleteUnattachedEbsVolume,
        Func<TResult> onUpgradeEbsVolumeType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SnapshotAndDeleteUnattachedEbsVolume => onSnapshotAndDeleteUnattachedEbsVolume(),
            _ when this == UpgradeEbsVolumeType => onUpgradeEbsVolumeType(),
            _ => otherwise(Value)
        };

    public void Match(Action onSnapshotAndDeleteUnattachedEbsVolume,
        Action onUpgradeEbsVolumeType,
        Action<string> otherwise)
    {
        if (this == SnapshotAndDeleteUnattachedEbsVolume) onSnapshotAndDeleteUnattachedEbsVolume();
        else if (this == UpgradeEbsVolumeType) onUpgradeEbsVolumeType();
        else otherwise(Value);
    }
}
