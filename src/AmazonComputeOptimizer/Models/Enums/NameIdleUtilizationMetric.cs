using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the utilization metric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameIdleUtilizationMetric>))]
public sealed class NameIdleUtilizationMetric : OpenStringEnum<NameIdleUtilizationMetric>
{
    private NameIdleUtilizationMetric(string value) : base(value)
    {
    }

    public static readonly NameIdleUtilizationMetric Cpu = new("CPU");

    public static readonly NameIdleUtilizationMetric Memory = new("Memory");

    public static readonly NameIdleUtilizationMetric NetworkOutBytesPerSecond = new("NetworkOutBytesPerSecond");

    public static readonly NameIdleUtilizationMetric NetworkInBytesPerSecond = new("NetworkInBytesPerSecond");

    public static readonly NameIdleUtilizationMetric DatabaseConnections = new("DatabaseConnections");

    public static readonly NameIdleUtilizationMetric EbsVolumeReadIops = new("EBSVolumeReadIOPS");

    public static readonly NameIdleUtilizationMetric EbsVolumeWriteIops = new("EBSVolumeWriteIOPS");

    public static readonly NameIdleUtilizationMetric VolumeReadOpsPerSecond = new("VolumeReadOpsPerSecond");

    public static readonly NameIdleUtilizationMetric VolumeWriteOpsPerSecond = new("VolumeWriteOpsPerSecond");

    public static readonly NameIdleUtilizationMetric ActiveConnectionCount = new("ActiveConnectionCount");

    public static readonly NameIdleUtilizationMetric PacketsInFromSource = new("PacketsInFromSource");

    public static readonly NameIdleUtilizationMetric PacketsInFromDestination = new("PacketsInFromDestination");

    public static readonly NameIdleUtilizationMetric ConsumedReadCapacityUnits = new("ConsumedReadCapacityUnits");

    public static readonly NameIdleUtilizationMetric ConsumedWriteCapacityUnits = new("ConsumedWriteCapacityUnits");

    public static readonly NameIdleUtilizationMetric ConsumedChangeDataCaptureUnits = new(
        "ConsumedChangeDataCaptureUnits");

    public static readonly NameIdleUtilizationMetric NewConnections = new("NewConnections");

    public static readonly NameIdleUtilizationMetric EngineCpuUtilization = new("EngineCPUUtilization");

    public static readonly NameIdleUtilizationMetric CacheHits = new("CacheHits");

    public static readonly NameIdleUtilizationMetric CacheMisses = new("CacheMisses");

    public static readonly NameIdleUtilizationMetric KeyspaceHits = new("KeyspaceHits");

    public static readonly NameIdleUtilizationMetric KeyspaceMisses = new("KeyspaceMisses");

    public static readonly NameIdleUtilizationMetric IsIdle = new("IsIdle");

    public static readonly NameIdleUtilizationMetric UserConnected = new("UserConnected");

    public static readonly NameIdleUtilizationMetric Invocations = new("Invocations");

    public static readonly NameIdleUtilizationMetric GetTypeCmds = new("GetTypeCmds");

    public static readonly NameIdleUtilizationMetric SetTypeCmds = new("SetTypeCmds");

    public static readonly NameIdleUtilizationMetric ElastiCacheProcessingUnits = new("ElastiCacheProcessingUnits");

    public static readonly NameIdleUtilizationMetric CurrConnections = new("CurrConnections");

    public TResult Match<TResult>(Func<TResult> onCpu,
        Func<TResult> onMemory,
        Func<TResult> onNetworkOutBytesPerSecond,
        Func<TResult> onNetworkInBytesPerSecond,
        Func<TResult> onDatabaseConnections,
        Func<TResult> onEbsVolumeReadIops,
        Func<TResult> onEbsVolumeWriteIops,
        Func<TResult> onVolumeReadOpsPerSecond,
        Func<TResult> onVolumeWriteOpsPerSecond,
        Func<TResult> onActiveConnectionCount,
        Func<TResult> onPacketsInFromSource,
        Func<TResult> onPacketsInFromDestination,
        Func<TResult> onConsumedReadCapacityUnits,
        Func<TResult> onConsumedWriteCapacityUnits,
        Func<TResult> onConsumedChangeDataCaptureUnits,
        Func<TResult> onNewConnections,
        Func<TResult> onEngineCpuUtilization,
        Func<TResult> onCacheHits,
        Func<TResult> onCacheMisses,
        Func<TResult> onKeyspaceHits,
        Func<TResult> onKeyspaceMisses,
        Func<TResult> onIsIdle,
        Func<TResult> onUserConnected,
        Func<TResult> onInvocations,
        Func<TResult> onGetTypeCmds,
        Func<TResult> onSetTypeCmds,
        Func<TResult> onElastiCacheProcessingUnits,
        Func<TResult> onCurrConnections,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cpu => onCpu(),
            _ when this == Memory => onMemory(),
            _ when this == NetworkOutBytesPerSecond => onNetworkOutBytesPerSecond(),
            _ when this == NetworkInBytesPerSecond => onNetworkInBytesPerSecond(),
            _ when this == DatabaseConnections => onDatabaseConnections(),
            _ when this == EbsVolumeReadIops => onEbsVolumeReadIops(),
            _ when this == EbsVolumeWriteIops => onEbsVolumeWriteIops(),
            _ when this == VolumeReadOpsPerSecond => onVolumeReadOpsPerSecond(),
            _ when this == VolumeWriteOpsPerSecond => onVolumeWriteOpsPerSecond(),
            _ when this == ActiveConnectionCount => onActiveConnectionCount(),
            _ when this == PacketsInFromSource => onPacketsInFromSource(),
            _ when this == PacketsInFromDestination => onPacketsInFromDestination(),
            _ when this == ConsumedReadCapacityUnits => onConsumedReadCapacityUnits(),
            _ when this == ConsumedWriteCapacityUnits => onConsumedWriteCapacityUnits(),
            _ when this == ConsumedChangeDataCaptureUnits => onConsumedChangeDataCaptureUnits(),
            _ when this == NewConnections => onNewConnections(),
            _ when this == EngineCpuUtilization => onEngineCpuUtilization(),
            _ when this == CacheHits => onCacheHits(),
            _ when this == CacheMisses => onCacheMisses(),
            _ when this == KeyspaceHits => onKeyspaceHits(),
            _ when this == KeyspaceMisses => onKeyspaceMisses(),
            _ when this == IsIdle => onIsIdle(),
            _ when this == UserConnected => onUserConnected(),
            _ when this == Invocations => onInvocations(),
            _ when this == GetTypeCmds => onGetTypeCmds(),
            _ when this == SetTypeCmds => onSetTypeCmds(),
            _ when this == ElastiCacheProcessingUnits => onElastiCacheProcessingUnits(),
            _ when this == CurrConnections => onCurrConnections(),
            _ => otherwise(Value)
        };

    public void Match(Action onCpu,
        Action onMemory,
        Action onNetworkOutBytesPerSecond,
        Action onNetworkInBytesPerSecond,
        Action onDatabaseConnections,
        Action onEbsVolumeReadIops,
        Action onEbsVolumeWriteIops,
        Action onVolumeReadOpsPerSecond,
        Action onVolumeWriteOpsPerSecond,
        Action onActiveConnectionCount,
        Action onPacketsInFromSource,
        Action onPacketsInFromDestination,
        Action onConsumedReadCapacityUnits,
        Action onConsumedWriteCapacityUnits,
        Action onConsumedChangeDataCaptureUnits,
        Action onNewConnections,
        Action onEngineCpuUtilization,
        Action onCacheHits,
        Action onCacheMisses,
        Action onKeyspaceHits,
        Action onKeyspaceMisses,
        Action onIsIdle,
        Action onUserConnected,
        Action onInvocations,
        Action onGetTypeCmds,
        Action onSetTypeCmds,
        Action onElastiCacheProcessingUnits,
        Action onCurrConnections,
        Action<string> otherwise)
    {
        if (this == Cpu) onCpu();
        else if (this == Memory) onMemory();
        else if (this == NetworkOutBytesPerSecond) onNetworkOutBytesPerSecond();
        else if (this == NetworkInBytesPerSecond) onNetworkInBytesPerSecond();
        else if (this == DatabaseConnections) onDatabaseConnections();
        else if (this == EbsVolumeReadIops) onEbsVolumeReadIops();
        else if (this == EbsVolumeWriteIops) onEbsVolumeWriteIops();
        else if (this == VolumeReadOpsPerSecond) onVolumeReadOpsPerSecond();
        else if (this == VolumeWriteOpsPerSecond) onVolumeWriteOpsPerSecond();
        else if (this == ActiveConnectionCount) onActiveConnectionCount();
        else if (this == PacketsInFromSource) onPacketsInFromSource();
        else if (this == PacketsInFromDestination) onPacketsInFromDestination();
        else if (this == ConsumedReadCapacityUnits) onConsumedReadCapacityUnits();
        else if (this == ConsumedWriteCapacityUnits) onConsumedWriteCapacityUnits();
        else if (this == ConsumedChangeDataCaptureUnits) onConsumedChangeDataCaptureUnits();
        else if (this == NewConnections) onNewConnections();
        else if (this == EngineCpuUtilization) onEngineCpuUtilization();
        else if (this == CacheHits) onCacheHits();
        else if (this == CacheMisses) onCacheMisses();
        else if (this == KeyspaceHits) onKeyspaceHits();
        else if (this == KeyspaceMisses) onKeyspaceMisses();
        else if (this == IsIdle) onIsIdle();
        else if (this == UserConnected) onUserConnected();
        else if (this == Invocations) onInvocations();
        else if (this == GetTypeCmds) onGetTypeCmds();
        else if (this == SetTypeCmds) onSetTypeCmds();
        else if (this == ElastiCacheProcessingUnits) onElastiCacheProcessingUnits();
        else if (this == CurrConnections) onCurrConnections();
        else otherwise(Value);
    }
}
