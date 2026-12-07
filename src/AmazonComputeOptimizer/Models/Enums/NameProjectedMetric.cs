using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the projected utilization metric. The following projected utilization metrics are returned: Cpu - The projected percentage of allocated EC2 compute units that would be in use on the recommendation option had you used that resource during the analyzed period. This metric identifies the processing power required to run an application on the recommendation option. Depending on the instance type, tools in your operating system can show a lower percentage than CloudWatch when the instance is not allocated a full processor core. Memory - The percentage of memory that would be in use on t
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameProjectedMetric>))]
public sealed class NameProjectedMetric : OpenStringEnum<NameProjectedMetric>
{
    private NameProjectedMetric(string value) : base(value)
    {
    }

    public static readonly NameProjectedMetric Cpu = new("Cpu");

    public static readonly NameProjectedMetric Memory = new("Memory");

    public static readonly NameProjectedMetric EbsReadOpsPerSecond = new("EBS_READ_OPS_PER_SECOND");

    public static readonly NameProjectedMetric EbsWriteOpsPerSecond = new("EBS_WRITE_OPS_PER_SECOND");

    public static readonly NameProjectedMetric EbsReadBytesPerSecond = new("EBS_READ_BYTES_PER_SECOND");

    public static readonly NameProjectedMetric EbsWriteBytesPerSecond = new("EBS_WRITE_BYTES_PER_SECOND");

    public static readonly NameProjectedMetric DiskReadOpsPerSecond = new("DISK_READ_OPS_PER_SECOND");

    public static readonly NameProjectedMetric DiskWriteOpsPerSecond = new("DISK_WRITE_OPS_PER_SECOND");

    public static readonly NameProjectedMetric DiskReadBytesPerSecond = new("DISK_READ_BYTES_PER_SECOND");

    public static readonly NameProjectedMetric DiskWriteBytesPerSecond = new("DISK_WRITE_BYTES_PER_SECOND");

    public static readonly NameProjectedMetric NetworkInBytesPerSecond = new("NETWORK_IN_BYTES_PER_SECOND");

    public static readonly NameProjectedMetric NetworkOutBytesPerSecond = new("NETWORK_OUT_BYTES_PER_SECOND");

    public static readonly NameProjectedMetric NetworkPacketsInPerSecond = new("NETWORK_PACKETS_IN_PER_SECOND");

    public static readonly NameProjectedMetric NetworkPacketsOutPerSecond = new("NETWORK_PACKETS_OUT_PER_SECOND");

    public static readonly NameProjectedMetric GpuPercentage = new("GPU_PERCENTAGE");

    public static readonly NameProjectedMetric GpuMemoryPercentage = new("GPU_MEMORY_PERCENTAGE");

    public TResult Match<TResult>(Func<TResult> onCpu,
        Func<TResult> onMemory,
        Func<TResult> onEbsReadOpsPerSecond,
        Func<TResult> onEbsWriteOpsPerSecond,
        Func<TResult> onEbsReadBytesPerSecond,
        Func<TResult> onEbsWriteBytesPerSecond,
        Func<TResult> onDiskReadOpsPerSecond,
        Func<TResult> onDiskWriteOpsPerSecond,
        Func<TResult> onDiskReadBytesPerSecond,
        Func<TResult> onDiskWriteBytesPerSecond,
        Func<TResult> onNetworkInBytesPerSecond,
        Func<TResult> onNetworkOutBytesPerSecond,
        Func<TResult> onNetworkPacketsInPerSecond,
        Func<TResult> onNetworkPacketsOutPerSecond,
        Func<TResult> onGpuPercentage,
        Func<TResult> onGpuMemoryPercentage,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cpu => onCpu(),
            _ when this == Memory => onMemory(),
            _ when this == EbsReadOpsPerSecond => onEbsReadOpsPerSecond(),
            _ when this == EbsWriteOpsPerSecond => onEbsWriteOpsPerSecond(),
            _ when this == EbsReadBytesPerSecond => onEbsReadBytesPerSecond(),
            _ when this == EbsWriteBytesPerSecond => onEbsWriteBytesPerSecond(),
            _ when this == DiskReadOpsPerSecond => onDiskReadOpsPerSecond(),
            _ when this == DiskWriteOpsPerSecond => onDiskWriteOpsPerSecond(),
            _ when this == DiskReadBytesPerSecond => onDiskReadBytesPerSecond(),
            _ when this == DiskWriteBytesPerSecond => onDiskWriteBytesPerSecond(),
            _ when this == NetworkInBytesPerSecond => onNetworkInBytesPerSecond(),
            _ when this == NetworkOutBytesPerSecond => onNetworkOutBytesPerSecond(),
            _ when this == NetworkPacketsInPerSecond => onNetworkPacketsInPerSecond(),
            _ when this == NetworkPacketsOutPerSecond => onNetworkPacketsOutPerSecond(),
            _ when this == GpuPercentage => onGpuPercentage(),
            _ when this == GpuMemoryPercentage => onGpuMemoryPercentage(),
            _ => otherwise(Value)
        };

    public void Match(Action onCpu,
        Action onMemory,
        Action onEbsReadOpsPerSecond,
        Action onEbsWriteOpsPerSecond,
        Action onEbsReadBytesPerSecond,
        Action onEbsWriteBytesPerSecond,
        Action onDiskReadOpsPerSecond,
        Action onDiskWriteOpsPerSecond,
        Action onDiskReadBytesPerSecond,
        Action onDiskWriteBytesPerSecond,
        Action onNetworkInBytesPerSecond,
        Action onNetworkOutBytesPerSecond,
        Action onNetworkPacketsInPerSecond,
        Action onNetworkPacketsOutPerSecond,
        Action onGpuPercentage,
        Action onGpuMemoryPercentage,
        Action<string> otherwise)
    {
        if (this == Cpu) onCpu();
        else if (this == Memory) onMemory();
        else if (this == EbsReadOpsPerSecond) onEbsReadOpsPerSecond();
        else if (this == EbsWriteOpsPerSecond) onEbsWriteOpsPerSecond();
        else if (this == EbsReadBytesPerSecond) onEbsReadBytesPerSecond();
        else if (this == EbsWriteBytesPerSecond) onEbsWriteBytesPerSecond();
        else if (this == DiskReadOpsPerSecond) onDiskReadOpsPerSecond();
        else if (this == DiskWriteOpsPerSecond) onDiskWriteOpsPerSecond();
        else if (this == DiskReadBytesPerSecond) onDiskReadBytesPerSecond();
        else if (this == DiskWriteBytesPerSecond) onDiskWriteBytesPerSecond();
        else if (this == NetworkInBytesPerSecond) onNetworkInBytesPerSecond();
        else if (this == NetworkOutBytesPerSecond) onNetworkOutBytesPerSecond();
        else if (this == NetworkPacketsInPerSecond) onNetworkPacketsInPerSecond();
        else if (this == NetworkPacketsOutPerSecond) onNetworkPacketsOutPerSecond();
        else if (this == GpuPercentage) onGpuPercentage();
        else if (this == GpuMemoryPercentage) onGpuMemoryPercentage();
        else otherwise(Value);
    }
}
