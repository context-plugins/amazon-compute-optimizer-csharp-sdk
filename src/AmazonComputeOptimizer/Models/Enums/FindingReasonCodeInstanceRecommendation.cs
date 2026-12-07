using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FindingReasonCodeInstanceRecommendation>))]
public sealed class FindingReasonCodeInstanceRecommendation : OpenStringEnum<FindingReasonCodeInstanceRecommendation>
{
    private FindingReasonCodeInstanceRecommendation(string value) : base(value)
    {
    }

    public static readonly FindingReasonCodeInstanceRecommendation CpuOverprovisioned = new("CPUOverprovisioned");

    public static readonly FindingReasonCodeInstanceRecommendation CpuUnderprovisioned = new("CPUUnderprovisioned");

    public static readonly FindingReasonCodeInstanceRecommendation MemoryOverprovisioned = new("MemoryOverprovisioned");

    public static readonly FindingReasonCodeInstanceRecommendation MemoryUnderprovisioned = new(
        "MemoryUnderprovisioned");

    public static readonly FindingReasonCodeInstanceRecommendation EbsThroughputOverprovisioned = new(
        "EBSThroughputOverprovisioned");

    public static readonly FindingReasonCodeInstanceRecommendation EbsThroughputUnderprovisioned = new(
        "EBSThroughputUnderprovisioned");

    public static readonly FindingReasonCodeInstanceRecommendation EbsiopsOverprovisioned = new(
        "EBSIOPSOverprovisioned");

    public static readonly FindingReasonCodeInstanceRecommendation EbsiopsUnderprovisioned = new(
        "EBSIOPSUnderprovisioned");

    public static readonly FindingReasonCodeInstanceRecommendation NetworkBandwidthOverprovisioned = new(
        "NetworkBandwidthOverprovisioned");

    public static readonly FindingReasonCodeInstanceRecommendation NetworkBandwidthUnderprovisioned = new(
        "NetworkBandwidthUnderprovisioned");

    public static readonly FindingReasonCodeInstanceRecommendation NetworkPpsOverprovisioned = new(
        "NetworkPPSOverprovisioned");

    public static readonly FindingReasonCodeInstanceRecommendation NetworkPpsUnderprovisioned = new(
        "NetworkPPSUnderprovisioned");

    public static readonly FindingReasonCodeInstanceRecommendation DiskIopsOverprovisioned = new(
        "DiskIOPSOverprovisioned");

    public static readonly FindingReasonCodeInstanceRecommendation DiskIopsUnderprovisioned = new(
        "DiskIOPSUnderprovisioned");

    public static readonly FindingReasonCodeInstanceRecommendation DiskThroughputOverprovisioned = new(
        "DiskThroughputOverprovisioned");

    public static readonly FindingReasonCodeInstanceRecommendation DiskThroughputUnderprovisioned = new(
        "DiskThroughputUnderprovisioned");

    public static readonly FindingReasonCodeInstanceRecommendation GpuUnderprovisioned = new("GPUUnderprovisioned");

    public static readonly FindingReasonCodeInstanceRecommendation GpuOverprovisioned = new("GPUOverprovisioned");

    public static readonly FindingReasonCodeInstanceRecommendation GpuMemoryUnderprovisioned = new(
        "GPUMemoryUnderprovisioned");

    public static readonly FindingReasonCodeInstanceRecommendation GpuMemoryOverprovisioned = new(
        "GPUMemoryOverprovisioned");

    public TResult Match<TResult>(Func<TResult> onCpuOverprovisioned,
        Func<TResult> onCpuUnderprovisioned,
        Func<TResult> onMemoryOverprovisioned,
        Func<TResult> onMemoryUnderprovisioned,
        Func<TResult> onEbsThroughputOverprovisioned,
        Func<TResult> onEbsThroughputUnderprovisioned,
        Func<TResult> onEbsiopsOverprovisioned,
        Func<TResult> onEbsiopsUnderprovisioned,
        Func<TResult> onNetworkBandwidthOverprovisioned,
        Func<TResult> onNetworkBandwidthUnderprovisioned,
        Func<TResult> onNetworkPpsOverprovisioned,
        Func<TResult> onNetworkPpsUnderprovisioned,
        Func<TResult> onDiskIopsOverprovisioned,
        Func<TResult> onDiskIopsUnderprovisioned,
        Func<TResult> onDiskThroughputOverprovisioned,
        Func<TResult> onDiskThroughputUnderprovisioned,
        Func<TResult> onGpuUnderprovisioned,
        Func<TResult> onGpuOverprovisioned,
        Func<TResult> onGpuMemoryUnderprovisioned,
        Func<TResult> onGpuMemoryOverprovisioned,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CpuOverprovisioned => onCpuOverprovisioned(),
            _ when this == CpuUnderprovisioned => onCpuUnderprovisioned(),
            _ when this == MemoryOverprovisioned => onMemoryOverprovisioned(),
            _ when this == MemoryUnderprovisioned => onMemoryUnderprovisioned(),
            _ when this == EbsThroughputOverprovisioned => onEbsThroughputOverprovisioned(),
            _ when this == EbsThroughputUnderprovisioned => onEbsThroughputUnderprovisioned(),
            _ when this == EbsiopsOverprovisioned => onEbsiopsOverprovisioned(),
            _ when this == EbsiopsUnderprovisioned => onEbsiopsUnderprovisioned(),
            _ when this == NetworkBandwidthOverprovisioned => onNetworkBandwidthOverprovisioned(),
            _ when this == NetworkBandwidthUnderprovisioned => onNetworkBandwidthUnderprovisioned(),
            _ when this == NetworkPpsOverprovisioned => onNetworkPpsOverprovisioned(),
            _ when this == NetworkPpsUnderprovisioned => onNetworkPpsUnderprovisioned(),
            _ when this == DiskIopsOverprovisioned => onDiskIopsOverprovisioned(),
            _ when this == DiskIopsUnderprovisioned => onDiskIopsUnderprovisioned(),
            _ when this == DiskThroughputOverprovisioned => onDiskThroughputOverprovisioned(),
            _ when this == DiskThroughputUnderprovisioned => onDiskThroughputUnderprovisioned(),
            _ when this == GpuUnderprovisioned => onGpuUnderprovisioned(),
            _ when this == GpuOverprovisioned => onGpuOverprovisioned(),
            _ when this == GpuMemoryUnderprovisioned => onGpuMemoryUnderprovisioned(),
            _ when this == GpuMemoryOverprovisioned => onGpuMemoryOverprovisioned(),
            _ => otherwise(Value)
        };

    public void Match(Action onCpuOverprovisioned,
        Action onCpuUnderprovisioned,
        Action onMemoryOverprovisioned,
        Action onMemoryUnderprovisioned,
        Action onEbsThroughputOverprovisioned,
        Action onEbsThroughputUnderprovisioned,
        Action onEbsiopsOverprovisioned,
        Action onEbsiopsUnderprovisioned,
        Action onNetworkBandwidthOverprovisioned,
        Action onNetworkBandwidthUnderprovisioned,
        Action onNetworkPpsOverprovisioned,
        Action onNetworkPpsUnderprovisioned,
        Action onDiskIopsOverprovisioned,
        Action onDiskIopsUnderprovisioned,
        Action onDiskThroughputOverprovisioned,
        Action onDiskThroughputUnderprovisioned,
        Action onGpuUnderprovisioned,
        Action onGpuOverprovisioned,
        Action onGpuMemoryUnderprovisioned,
        Action onGpuMemoryOverprovisioned,
        Action<string> otherwise)
    {
        if (this == CpuOverprovisioned) onCpuOverprovisioned();
        else if (this == CpuUnderprovisioned) onCpuUnderprovisioned();
        else if (this == MemoryOverprovisioned) onMemoryOverprovisioned();
        else if (this == MemoryUnderprovisioned) onMemoryUnderprovisioned();
        else if (this == EbsThroughputOverprovisioned) onEbsThroughputOverprovisioned();
        else if (this == EbsThroughputUnderprovisioned) onEbsThroughputUnderprovisioned();
        else if (this == EbsiopsOverprovisioned) onEbsiopsOverprovisioned();
        else if (this == EbsiopsUnderprovisioned) onEbsiopsUnderprovisioned();
        else if (this == NetworkBandwidthOverprovisioned) onNetworkBandwidthOverprovisioned();
        else if (this == NetworkBandwidthUnderprovisioned) onNetworkBandwidthUnderprovisioned();
        else if (this == NetworkPpsOverprovisioned) onNetworkPpsOverprovisioned();
        else if (this == NetworkPpsUnderprovisioned) onNetworkPpsUnderprovisioned();
        else if (this == DiskIopsOverprovisioned) onDiskIopsOverprovisioned();
        else if (this == DiskIopsUnderprovisioned) onDiskIopsUnderprovisioned();
        else if (this == DiskThroughputOverprovisioned) onDiskThroughputOverprovisioned();
        else if (this == DiskThroughputUnderprovisioned) onDiskThroughputUnderprovisioned();
        else if (this == GpuUnderprovisioned) onGpuUnderprovisioned();
        else if (this == GpuOverprovisioned) onGpuOverprovisioned();
        else if (this == GpuMemoryUnderprovisioned) onGpuMemoryUnderprovisioned();
        else if (this == GpuMemoryOverprovisioned) onGpuMemoryOverprovisioned();
        else otherwise(Value);
    }
}
