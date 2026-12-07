using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the projected metric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameRdsDatabaseProjectedMetric>))]
public sealed class NameRdsDatabaseProjectedMetric : OpenStringEnum<NameRdsDatabaseProjectedMetric>
{
    private NameRdsDatabaseProjectedMetric(string value) : base(value)
    {
    }

    public static readonly NameRdsDatabaseProjectedMetric Cpu = new("CPU");

    public static readonly NameRdsDatabaseProjectedMetric Memory = new("Memory");

    public static readonly NameRdsDatabaseProjectedMetric EbsVolumeStorageSpaceUtilization = new(
        "EBSVolumeStorageSpaceUtilization");

    public static readonly NameRdsDatabaseProjectedMetric NetworkReceiveThroughput = new("NetworkReceiveThroughput");

    public static readonly NameRdsDatabaseProjectedMetric NetworkTransmitThroughput = new("NetworkTransmitThroughput");

    public static readonly NameRdsDatabaseProjectedMetric EbsVolumeReadIops = new("EBSVolumeReadIOPS");

    public static readonly NameRdsDatabaseProjectedMetric EbsVolumeWriteIops = new("EBSVolumeWriteIOPS");

    public static readonly NameRdsDatabaseProjectedMetric EbsVolumeReadThroughput = new("EBSVolumeReadThroughput");

    public static readonly NameRdsDatabaseProjectedMetric EbsVolumeWriteThroughput = new("EBSVolumeWriteThroughput");

    public static readonly NameRdsDatabaseProjectedMetric DatabaseConnections = new("DatabaseConnections");

    public static readonly NameRdsDatabaseProjectedMetric StorageNetworkReceiveThroughput = new(
        "StorageNetworkReceiveThroughput");

    public static readonly NameRdsDatabaseProjectedMetric StorageNetworkTransmitThroughput = new(
        "StorageNetworkTransmitThroughput");

    public static readonly NameRdsDatabaseProjectedMetric AuroraMemoryHealthState = new("AuroraMemoryHealthState");

    public static readonly NameRdsDatabaseProjectedMetric AuroraMemoryNumDeclinedSql = new(
        "AuroraMemoryNumDeclinedSql");

    public static readonly NameRdsDatabaseProjectedMetric AuroraMemoryNumKillConnTotal = new(
        "AuroraMemoryNumKillConnTotal");

    public static readonly NameRdsDatabaseProjectedMetric AuroraMemoryNumKillQueryTotal = new(
        "AuroraMemoryNumKillQueryTotal");

    public static readonly NameRdsDatabaseProjectedMetric ReadIopsEphemeralStorage = new("ReadIOPSEphemeralStorage");

    public static readonly NameRdsDatabaseProjectedMetric WriteIopsEphemeralStorage = new("WriteIOPSEphemeralStorage");

    public static readonly NameRdsDatabaseProjectedMetric VolumeReadIoPs = new("VolumeReadIOPs");

    public static readonly NameRdsDatabaseProjectedMetric VolumeBytesUsed = new("VolumeBytesUsed");

    public static readonly NameRdsDatabaseProjectedMetric VolumeWriteIoPs = new("VolumeWriteIOPs");

    public TResult Match<TResult>(Func<TResult> onCpu,
        Func<TResult> onMemory,
        Func<TResult> onEbsVolumeStorageSpaceUtilization,
        Func<TResult> onNetworkReceiveThroughput,
        Func<TResult> onNetworkTransmitThroughput,
        Func<TResult> onEbsVolumeReadIops,
        Func<TResult> onEbsVolumeWriteIops,
        Func<TResult> onEbsVolumeReadThroughput,
        Func<TResult> onEbsVolumeWriteThroughput,
        Func<TResult> onDatabaseConnections,
        Func<TResult> onStorageNetworkReceiveThroughput,
        Func<TResult> onStorageNetworkTransmitThroughput,
        Func<TResult> onAuroraMemoryHealthState,
        Func<TResult> onAuroraMemoryNumDeclinedSql,
        Func<TResult> onAuroraMemoryNumKillConnTotal,
        Func<TResult> onAuroraMemoryNumKillQueryTotal,
        Func<TResult> onReadIopsEphemeralStorage,
        Func<TResult> onWriteIopsEphemeralStorage,
        Func<TResult> onVolumeReadIoPs,
        Func<TResult> onVolumeBytesUsed,
        Func<TResult> onVolumeWriteIoPs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cpu => onCpu(),
            _ when this == Memory => onMemory(),
            _ when this == EbsVolumeStorageSpaceUtilization => onEbsVolumeStorageSpaceUtilization(),
            _ when this == NetworkReceiveThroughput => onNetworkReceiveThroughput(),
            _ when this == NetworkTransmitThroughput => onNetworkTransmitThroughput(),
            _ when this == EbsVolumeReadIops => onEbsVolumeReadIops(),
            _ when this == EbsVolumeWriteIops => onEbsVolumeWriteIops(),
            _ when this == EbsVolumeReadThroughput => onEbsVolumeReadThroughput(),
            _ when this == EbsVolumeWriteThroughput => onEbsVolumeWriteThroughput(),
            _ when this == DatabaseConnections => onDatabaseConnections(),
            _ when this == StorageNetworkReceiveThroughput => onStorageNetworkReceiveThroughput(),
            _ when this == StorageNetworkTransmitThroughput => onStorageNetworkTransmitThroughput(),
            _ when this == AuroraMemoryHealthState => onAuroraMemoryHealthState(),
            _ when this == AuroraMemoryNumDeclinedSql => onAuroraMemoryNumDeclinedSql(),
            _ when this == AuroraMemoryNumKillConnTotal => onAuroraMemoryNumKillConnTotal(),
            _ when this == AuroraMemoryNumKillQueryTotal => onAuroraMemoryNumKillQueryTotal(),
            _ when this == ReadIopsEphemeralStorage => onReadIopsEphemeralStorage(),
            _ when this == WriteIopsEphemeralStorage => onWriteIopsEphemeralStorage(),
            _ when this == VolumeReadIoPs => onVolumeReadIoPs(),
            _ when this == VolumeBytesUsed => onVolumeBytesUsed(),
            _ when this == VolumeWriteIoPs => onVolumeWriteIoPs(),
            _ => otherwise(Value)
        };

    public void Match(Action onCpu,
        Action onMemory,
        Action onEbsVolumeStorageSpaceUtilization,
        Action onNetworkReceiveThroughput,
        Action onNetworkTransmitThroughput,
        Action onEbsVolumeReadIops,
        Action onEbsVolumeWriteIops,
        Action onEbsVolumeReadThroughput,
        Action onEbsVolumeWriteThroughput,
        Action onDatabaseConnections,
        Action onStorageNetworkReceiveThroughput,
        Action onStorageNetworkTransmitThroughput,
        Action onAuroraMemoryHealthState,
        Action onAuroraMemoryNumDeclinedSql,
        Action onAuroraMemoryNumKillConnTotal,
        Action onAuroraMemoryNumKillQueryTotal,
        Action onReadIopsEphemeralStorage,
        Action onWriteIopsEphemeralStorage,
        Action onVolumeReadIoPs,
        Action onVolumeBytesUsed,
        Action onVolumeWriteIoPs,
        Action<string> otherwise)
    {
        if (this == Cpu) onCpu();
        else if (this == Memory) onMemory();
        else if (this == EbsVolumeStorageSpaceUtilization) onEbsVolumeStorageSpaceUtilization();
        else if (this == NetworkReceiveThroughput) onNetworkReceiveThroughput();
        else if (this == NetworkTransmitThroughput) onNetworkTransmitThroughput();
        else if (this == EbsVolumeReadIops) onEbsVolumeReadIops();
        else if (this == EbsVolumeWriteIops) onEbsVolumeWriteIops();
        else if (this == EbsVolumeReadThroughput) onEbsVolumeReadThroughput();
        else if (this == EbsVolumeWriteThroughput) onEbsVolumeWriteThroughput();
        else if (this == DatabaseConnections) onDatabaseConnections();
        else if (this == StorageNetworkReceiveThroughput) onStorageNetworkReceiveThroughput();
        else if (this == StorageNetworkTransmitThroughput) onStorageNetworkTransmitThroughput();
        else if (this == AuroraMemoryHealthState) onAuroraMemoryHealthState();
        else if (this == AuroraMemoryNumDeclinedSql) onAuroraMemoryNumDeclinedSql();
        else if (this == AuroraMemoryNumKillConnTotal) onAuroraMemoryNumKillConnTotal();
        else if (this == AuroraMemoryNumKillQueryTotal) onAuroraMemoryNumKillQueryTotal();
        else if (this == ReadIopsEphemeralStorage) onReadIopsEphemeralStorage();
        else if (this == WriteIopsEphemeralStorage) onWriteIopsEphemeralStorage();
        else if (this == VolumeReadIoPs) onVolumeReadIoPs();
        else if (this == VolumeBytesUsed) onVolumeBytesUsed();
        else if (this == VolumeWriteIoPs) onVolumeWriteIoPs();
        else otherwise(Value);
    }
}
