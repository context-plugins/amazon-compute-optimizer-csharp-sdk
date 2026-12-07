using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Models;

public record VolumeConfiguration
{
    /// <summary>
    /// The volume type. The volume types can be the following: General Purpose SSD gp2 and gp3 Provisioned IOPS SSD io1, io2, and io2 Block Express Throughput Optimized HDD st1 Cold HDD sc1 Magnetic volumes standard
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeType")]
    public string? VolumeType { get; init; }

    /// <summary>
    /// The size of the volume, in GiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeSize")]
    public int? VolumeSize { get; init; }

    /// <summary>
    /// The baseline IOPS of the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeBaselineIOPS")]
    public int? VolumeBaselineIops { get; init; }

    /// <summary>
    /// The burst IOPS of the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeBurstIOPS")]
    public int? VolumeBurstIops { get; init; }

    /// <summary>
    /// The baseline throughput of the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeBaselineThroughput")]
    public int? VolumeBaselineThroughput { get; init; }

    /// <summary>
    /// The burst throughput of the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeBurstThroughput")]
    public int? VolumeBurstThroughput { get; init; }

    /// <summary>
    /// Contains the image used to boot the instance during launch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rootVolume")]
    public bool? RootVolume { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
