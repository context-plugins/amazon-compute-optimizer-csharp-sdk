using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StorageFindingReasonCode>))]
public sealed class StorageFindingReasonCode : OpenStringEnum<StorageFindingReasonCode>
{
    private StorageFindingReasonCode(string value) : base(value)
    {
    }

    public static readonly StorageFindingReasonCode EbsVolumeAllocatedStorageUnderprovisioned = new(
        "EBSVolumeAllocatedStorageUnderprovisioned");

    public static readonly StorageFindingReasonCode EbsVolumeThroughputUnderprovisioned = new(
        "EBSVolumeThroughputUnderprovisioned");

    public static readonly StorageFindingReasonCode EbsVolumeIopsOverprovisioned = new("EBSVolumeIOPSOverprovisioned");

    public static readonly StorageFindingReasonCode EbsVolumeThroughputOverprovisioned = new(
        "EBSVolumeThroughputOverprovisioned");

    public static readonly StorageFindingReasonCode NewGenerationStorageTypeAvailable = new(
        "NewGenerationStorageTypeAvailable");

    public static readonly StorageFindingReasonCode DbClusterStorageOptionAvailable = new(
        "DBClusterStorageOptionAvailable");

    public static readonly StorageFindingReasonCode DbClusterStorageSavingsAvailable = new(
        "DBClusterStorageSavingsAvailable");

    public TResult Match<TResult>(Func<TResult> onEbsVolumeAllocatedStorageUnderprovisioned,
        Func<TResult> onEbsVolumeThroughputUnderprovisioned,
        Func<TResult> onEbsVolumeIopsOverprovisioned,
        Func<TResult> onEbsVolumeThroughputOverprovisioned,
        Func<TResult> onNewGenerationStorageTypeAvailable,
        Func<TResult> onDbClusterStorageOptionAvailable,
        Func<TResult> onDbClusterStorageSavingsAvailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EbsVolumeAllocatedStorageUnderprovisioned => onEbsVolumeAllocatedStorageUnderprovisioned(),
            _ when this == EbsVolumeThroughputUnderprovisioned => onEbsVolumeThroughputUnderprovisioned(),
            _ when this == EbsVolumeIopsOverprovisioned => onEbsVolumeIopsOverprovisioned(),
            _ when this == EbsVolumeThroughputOverprovisioned => onEbsVolumeThroughputOverprovisioned(),
            _ when this == NewGenerationStorageTypeAvailable => onNewGenerationStorageTypeAvailable(),
            _ when this == DbClusterStorageOptionAvailable => onDbClusterStorageOptionAvailable(),
            _ when this == DbClusterStorageSavingsAvailable => onDbClusterStorageSavingsAvailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onEbsVolumeAllocatedStorageUnderprovisioned,
        Action onEbsVolumeThroughputUnderprovisioned,
        Action onEbsVolumeIopsOverprovisioned,
        Action onEbsVolumeThroughputOverprovisioned,
        Action onNewGenerationStorageTypeAvailable,
        Action onDbClusterStorageOptionAvailable,
        Action onDbClusterStorageSavingsAvailable,
        Action<string> otherwise)
    {
        if (this == EbsVolumeAllocatedStorageUnderprovisioned) onEbsVolumeAllocatedStorageUnderprovisioned();
        else if (this == EbsVolumeThroughputUnderprovisioned) onEbsVolumeThroughputUnderprovisioned();
        else if (this == EbsVolumeIopsOverprovisioned) onEbsVolumeIopsOverprovisioned();
        else if (this == EbsVolumeThroughputOverprovisioned) onEbsVolumeThroughputOverprovisioned();
        else if (this == NewGenerationStorageTypeAvailable) onNewGenerationStorageTypeAvailable();
        else if (this == DbClusterStorageOptionAvailable) onDbClusterStorageOptionAvailable();
        else if (this == DbClusterStorageSavingsAvailable) onDbClusterStorageSavingsAvailable();
        else otherwise(Value);
    }
}
