using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The type of recommended action being previewed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RecommendedActionTypePreviewResult>))]
public sealed class RecommendedActionTypePreviewResult : OpenStringEnum<RecommendedActionTypePreviewResult>
{
    private RecommendedActionTypePreviewResult(string value) : base(value)
    {
    }

    public static readonly RecommendedActionTypePreviewResult SnapshotAndDeleteUnattachedEbsVolume = new(
        "SnapshotAndDeleteUnattachedEbsVolume");

    public static readonly RecommendedActionTypePreviewResult UpgradeEbsVolumeType = new("UpgradeEbsVolumeType");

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
