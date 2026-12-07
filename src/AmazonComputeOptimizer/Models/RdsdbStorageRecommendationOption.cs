using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record RdsdbStorageRecommendationOption
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageConfiguration")]
    public DbStorageConfiguration? StorageConfiguration { get; init; }

    /// <summary>
    /// The rank identifier of the DB storage recommendation option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rank")]
    public int? Rank { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savingsOpportunity")]
    public SavingsOpportunity? SavingsOpportunity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savingsOpportunityAfterDiscounts")]
    public RdsStorageSavingsOpportunityAfterDiscounts? SavingsOpportunityAfterDiscounts { get; init; }

    /// <summary>
    /// The projected level of variation in monthly I/O costs for the DB storage recommendation option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("estimatedMonthlyVolumeIOPsCostVariation")]
    public EstimatedMonthlyVolumeIoPsCostVariation? EstimatedMonthlyVolumeIoPsCostVariation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
