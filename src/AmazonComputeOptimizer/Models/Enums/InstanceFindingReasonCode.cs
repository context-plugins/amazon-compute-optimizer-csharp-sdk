using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InstanceFindingReasonCode>))]
public sealed class InstanceFindingReasonCode : OpenStringEnum<InstanceFindingReasonCode>
{
    private InstanceFindingReasonCode(string value) : base(value)
    {
    }

    public static readonly InstanceFindingReasonCode CpuOverprovisioned = new("CPUOverprovisioned");

    public static readonly InstanceFindingReasonCode NetworkBandwidthOverprovisioned = new(
        "NetworkBandwidthOverprovisioned");

    public static readonly InstanceFindingReasonCode EbsiopsOverprovisioned = new("EBSIOPSOverprovisioned");

    public static readonly InstanceFindingReasonCode EbsiopsUnderprovisioned = new("EBSIOPSUnderprovisioned");

    public static readonly InstanceFindingReasonCode EbsThroughputOverprovisioned = new("EBSThroughputOverprovisioned");

    public static readonly InstanceFindingReasonCode CpuUnderprovisioned = new("CPUUnderprovisioned");

    public static readonly InstanceFindingReasonCode NetworkBandwidthUnderprovisioned = new(
        "NetworkBandwidthUnderprovisioned");

    public static readonly InstanceFindingReasonCode EbsThroughputUnderprovisioned = new(
        "EBSThroughputUnderprovisioned");

    public static readonly InstanceFindingReasonCode NewGenerationDbInstanceClassAvailable = new(
        "NewGenerationDBInstanceClassAvailable");

    public static readonly InstanceFindingReasonCode NewEngineVersionAvailable = new("NewEngineVersionAvailable");

    public static readonly InstanceFindingReasonCode DbClusterWriterUnderprovisioned = new(
        "DBClusterWriterUnderprovisioned");

    public static readonly InstanceFindingReasonCode MemoryUnderprovisioned = new("MemoryUnderprovisioned");

    public static readonly InstanceFindingReasonCode InstanceStorageReadIopsUnderprovisioned = new(
        "InstanceStorageReadIOPSUnderprovisioned");

    public static readonly InstanceFindingReasonCode InstanceStorageWriteIopsUnderprovisioned = new(
        "InstanceStorageWriteIOPSUnderprovisioned");

    public TResult Match<TResult>(Func<TResult> onCpuOverprovisioned,
        Func<TResult> onNetworkBandwidthOverprovisioned,
        Func<TResult> onEbsiopsOverprovisioned,
        Func<TResult> onEbsiopsUnderprovisioned,
        Func<TResult> onEbsThroughputOverprovisioned,
        Func<TResult> onCpuUnderprovisioned,
        Func<TResult> onNetworkBandwidthUnderprovisioned,
        Func<TResult> onEbsThroughputUnderprovisioned,
        Func<TResult> onNewGenerationDbInstanceClassAvailable,
        Func<TResult> onNewEngineVersionAvailable,
        Func<TResult> onDbClusterWriterUnderprovisioned,
        Func<TResult> onMemoryUnderprovisioned,
        Func<TResult> onInstanceStorageReadIopsUnderprovisioned,
        Func<TResult> onInstanceStorageWriteIopsUnderprovisioned,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CpuOverprovisioned => onCpuOverprovisioned(),
            _ when this == NetworkBandwidthOverprovisioned => onNetworkBandwidthOverprovisioned(),
            _ when this == EbsiopsOverprovisioned => onEbsiopsOverprovisioned(),
            _ when this == EbsiopsUnderprovisioned => onEbsiopsUnderprovisioned(),
            _ when this == EbsThroughputOverprovisioned => onEbsThroughputOverprovisioned(),
            _ when this == CpuUnderprovisioned => onCpuUnderprovisioned(),
            _ when this == NetworkBandwidthUnderprovisioned => onNetworkBandwidthUnderprovisioned(),
            _ when this == EbsThroughputUnderprovisioned => onEbsThroughputUnderprovisioned(),
            _ when this == NewGenerationDbInstanceClassAvailable => onNewGenerationDbInstanceClassAvailable(),
            _ when this == NewEngineVersionAvailable => onNewEngineVersionAvailable(),
            _ when this == DbClusterWriterUnderprovisioned => onDbClusterWriterUnderprovisioned(),
            _ when this == MemoryUnderprovisioned => onMemoryUnderprovisioned(),
            _ when this == InstanceStorageReadIopsUnderprovisioned => onInstanceStorageReadIopsUnderprovisioned(),
            _ when this == InstanceStorageWriteIopsUnderprovisioned => onInstanceStorageWriteIopsUnderprovisioned(),
            _ => otherwise(Value)
        };

    public void Match(Action onCpuOverprovisioned,
        Action onNetworkBandwidthOverprovisioned,
        Action onEbsiopsOverprovisioned,
        Action onEbsiopsUnderprovisioned,
        Action onEbsThroughputOverprovisioned,
        Action onCpuUnderprovisioned,
        Action onNetworkBandwidthUnderprovisioned,
        Action onEbsThroughputUnderprovisioned,
        Action onNewGenerationDbInstanceClassAvailable,
        Action onNewEngineVersionAvailable,
        Action onDbClusterWriterUnderprovisioned,
        Action onMemoryUnderprovisioned,
        Action onInstanceStorageReadIopsUnderprovisioned,
        Action onInstanceStorageWriteIopsUnderprovisioned,
        Action<string> otherwise)
    {
        if (this == CpuOverprovisioned) onCpuOverprovisioned();
        else if (this == NetworkBandwidthOverprovisioned) onNetworkBandwidthOverprovisioned();
        else if (this == EbsiopsOverprovisioned) onEbsiopsOverprovisioned();
        else if (this == EbsiopsUnderprovisioned) onEbsiopsUnderprovisioned();
        else if (this == EbsThroughputOverprovisioned) onEbsThroughputOverprovisioned();
        else if (this == CpuUnderprovisioned) onCpuUnderprovisioned();
        else if (this == NetworkBandwidthUnderprovisioned) onNetworkBandwidthUnderprovisioned();
        else if (this == EbsThroughputUnderprovisioned) onEbsThroughputUnderprovisioned();
        else if (this == NewGenerationDbInstanceClassAvailable) onNewGenerationDbInstanceClassAvailable();
        else if (this == NewEngineVersionAvailable) onNewEngineVersionAvailable();
        else if (this == DbClusterWriterUnderprovisioned) onDbClusterWriterUnderprovisioned();
        else if (this == MemoryUnderprovisioned) onMemoryUnderprovisioned();
        else if (this == InstanceStorageReadIopsUnderprovisioned) onInstanceStorageReadIopsUnderprovisioned();
        else if (this == InstanceStorageWriteIopsUnderprovisioned) onInstanceStorageWriteIopsUnderprovisioned();
        else otherwise(Value);
    }
}
