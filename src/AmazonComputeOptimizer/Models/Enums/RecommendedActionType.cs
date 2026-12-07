using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RecommendedActionType>))]
public sealed class RecommendedActionType : OpenStringEnum<RecommendedActionType>
{
    private RecommendedActionType(string value) : base(value)
    {
    }

    public static readonly RecommendedActionType SnapshotAndDeleteUnattachedEbsVolume = new(
        "SnapshotAndDeleteUnattachedEbsVolume");

    public static readonly RecommendedActionType UpgradeEbsVolumeType = new("UpgradeEbsVolumeType");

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
