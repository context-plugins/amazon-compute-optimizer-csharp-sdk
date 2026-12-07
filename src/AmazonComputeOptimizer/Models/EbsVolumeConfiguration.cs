using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Models;

public record EbsVolumeConfiguration
{
    /// <summary>
    /// The EBS volume type, such as gp2, gp3, io1, io2, st1, or sc1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// The size of the EBS volume in gibibytes (GiB).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sizeInGib")]
    public int? SizeInGib { get; init; }

    /// <summary>
    /// The number of I/O operations per second (IOPS) provisioned for the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iops")]
    public int? Iops { get; init; }

    /// <summary>
    /// The throughput in MiB/s provisioned for the volume (applicable to gp3, io1, and io2bx volumes).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("throughput")]
    public int? Throughput { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
