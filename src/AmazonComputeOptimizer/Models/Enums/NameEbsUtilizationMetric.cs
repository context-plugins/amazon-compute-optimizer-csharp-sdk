using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the utilization metric. The following utilization metrics are available: VolumeReadOpsPerSecond - The completed read operations per second from the volume in a specified period of time. Unit: Count VolumeWriteOpsPerSecond - The completed write operations per second to the volume in a specified period of time. Unit: Count VolumeReadBytesPerSecond - The bytes read per second from the volume in a specified period of time. Unit: Bytes VolumeWriteBytesPerSecond - The bytes written to the volume in a specified period of time. Unit: Bytes VolumeIOPSExceeded - Indicates whether the volume'
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameEbsUtilizationMetric>))]
public sealed class NameEbsUtilizationMetric : OpenStringEnum<NameEbsUtilizationMetric>
{
    private NameEbsUtilizationMetric(string value) : base(value)
    {
    }

    public static readonly NameEbsUtilizationMetric VolumeReadOpsPerSecond = new("VolumeReadOpsPerSecond");

    public static readonly NameEbsUtilizationMetric VolumeWriteOpsPerSecond = new("VolumeWriteOpsPerSecond");

    public static readonly NameEbsUtilizationMetric VolumeReadBytesPerSecond = new("VolumeReadBytesPerSecond");

    public static readonly NameEbsUtilizationMetric VolumeWriteBytesPerSecond = new("VolumeWriteBytesPerSecond");

    public static readonly NameEbsUtilizationMetric VolumeIopsExceeded = new("VolumeIOPSExceeded");

    public static readonly NameEbsUtilizationMetric VolumeThroughputExceeded = new("VolumeThroughputExceeded");

    public TResult Match<TResult>(Func<TResult> onVolumeReadOpsPerSecond,
        Func<TResult> onVolumeWriteOpsPerSecond,
        Func<TResult> onVolumeReadBytesPerSecond,
        Func<TResult> onVolumeWriteBytesPerSecond,
        Func<TResult> onVolumeIopsExceeded,
        Func<TResult> onVolumeThroughputExceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VolumeReadOpsPerSecond => onVolumeReadOpsPerSecond(),
            _ when this == VolumeWriteOpsPerSecond => onVolumeWriteOpsPerSecond(),
            _ when this == VolumeReadBytesPerSecond => onVolumeReadBytesPerSecond(),
            _ when this == VolumeWriteBytesPerSecond => onVolumeWriteBytesPerSecond(),
            _ when this == VolumeIopsExceeded => onVolumeIopsExceeded(),
            _ when this == VolumeThroughputExceeded => onVolumeThroughputExceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onVolumeReadOpsPerSecond,
        Action onVolumeWriteOpsPerSecond,
        Action onVolumeReadBytesPerSecond,
        Action onVolumeWriteBytesPerSecond,
        Action onVolumeIopsExceeded,
        Action onVolumeThroughputExceeded,
        Action<string> otherwise)
    {
        if (this == VolumeReadOpsPerSecond) onVolumeReadOpsPerSecond();
        else if (this == VolumeWriteOpsPerSecond) onVolumeWriteOpsPerSecond();
        else if (this == VolumeReadBytesPerSecond) onVolumeReadBytesPerSecond();
        else if (this == VolumeWriteBytesPerSecond) onVolumeWriteBytesPerSecond();
        else if (this == VolumeIopsExceeded) onVolumeIopsExceeded();
        else if (this == VolumeThroughputExceeded) onVolumeThroughputExceeded();
        else otherwise(Value);
    }
}
