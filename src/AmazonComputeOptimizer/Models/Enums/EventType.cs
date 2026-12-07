using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The type of automation event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventType>))]
public sealed class EventType : OpenStringEnum<EventType>
{
    private EventType(string value) : base(value)
    {
    }

    public static readonly EventType SnapshotAndDeleteUnattachedEbsVolume = new("SnapshotAndDeleteUnattachedEbsVolume");

    public static readonly EventType UpgradeEbsVolumeType = new("UpgradeEbsVolumeType");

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
