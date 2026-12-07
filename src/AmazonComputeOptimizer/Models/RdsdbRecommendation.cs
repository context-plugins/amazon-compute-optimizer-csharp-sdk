using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record RdsdbRecommendation
{
    /// <summary>
    /// The ARN of the current Amazon Aurora or RDS database. The following is the format of the ARN: arn:aws:rds:{region}:{accountId}:db:{resourceName}
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceArn")]
    public string? ResourceArn { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID of the Amazon Aurora or RDS database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The engine of the DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The database engine version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("engineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The promotion tier for the Aurora instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promotionTier")]
    public int? PromotionTier { get; init; }

    /// <summary>
    /// The DB instance class of the current Aurora or RDS DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentDBInstanceClass")]
    public string? CurrentDbInstanceClass { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentStorageConfiguration")]
    public DbStorageConfiguration? CurrentStorageConfiguration { get; init; }

    /// <summary>
    /// The identifier for DB cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dbClusterIdentifier")]
    public string? DbClusterIdentifier { get; init; }

    /// <summary>
    /// This indicates if the DB instance is idle or not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idle")]
    public IdleAwsComputeOptimizerOperationsApi? Idle { get; init; }

    /// <summary>
    /// The finding classification of an Amazon Aurora and RDS DB instance. For more information about finding classifications, see Finding classifications for Aurora and RDS databases in the Compute Optimizer User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceFinding")]
    public InstanceFinding? InstanceFinding { get; init; }

    /// <summary>
    /// The finding classification of Amazon RDS DB instance storage. For more information about finding classifications, see Finding classifications for Aurora and RDS databases in the Compute Optimizer User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageFinding")]
    public StorageFinding? StorageFinding { get; init; }

    /// <summary>
    /// The reason for the finding classification of a DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceFindingReasonCodes")]
    public IReadOnlyList<InstanceFindingReasonCode>? InstanceFindingReasonCodes { get; init; }

    /// <summary>
    /// The performance risk for the current DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentInstancePerformanceRisk")]
    public CurrentInstancePerformanceRisk? CurrentInstancePerformanceRisk { get; init; }

    /// <summary>
    /// The level of variation in monthly I/O costs for the current DB storage configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentStorageEstimatedMonthlyVolumeIOPsCostVariation")]
    public CurrentStorageEstimatedMonthlyVolumeIoPsCostVariation? CurrentStorageEstimatedMonthlyVolumeIoPsCostVariation { get; init; }

    /// <summary>
    /// The reason for the finding classification of RDS DB instance storage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageFindingReasonCodes")]
    public IReadOnlyList<StorageFindingReasonCode>? StorageFindingReasonCodes { get; init; }

    /// <summary>
    /// An array of objects that describe the recommendation options for the RDS DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceRecommendationOptions")]
    public IReadOnlyList<RdsdbInstanceRecommendationOption>? InstanceRecommendationOptions { get; init; }

    /// <summary>
    /// An array of objects that describe the recommendation options for DB instance storage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageRecommendationOptions")]
    public IReadOnlyList<RdsdbStorageRecommendationOption>? StorageRecommendationOptions { get; init; }

    /// <summary>
    /// An array of objects that describe the utilization metrics of the DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("utilizationMetrics")]
    public IReadOnlyList<RdsdbUtilizationMetric>? UtilizationMetrics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("effectiveRecommendationPreferences")]
    public RdsEffectiveRecommendationPreferences? EffectiveRecommendationPreferences { get; init; }

    /// <summary>
    /// The number of days the DB instance utilization metrics were analyzed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookbackPeriodInDays")]
    public double? LookbackPeriodInDays { get; init; }

    /// <summary>
    /// The timestamp of when the DB instance recommendation was last generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastRefreshTimestamp")]
    public DateTimeOffset? LastRefreshTimestamp { get; init; }

    /// <summary>
    /// A list of tags assigned to your DB instance recommendations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RdsdbRecommendation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceArn.ValueEquals(other.ResourceArn)
            && AccountId.ValueEquals(other.AccountId)
            && Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && PromotionTier.ValueEquals(other.PromotionTier)
            && CurrentDbInstanceClass.ValueEquals(other.CurrentDbInstanceClass)
            && CurrentStorageConfiguration.ValueEquals(other.CurrentStorageConfiguration)
            && DbClusterIdentifier.ValueEquals(other.DbClusterIdentifier)
            && Idle.ValueEquals(other.Idle)
            && InstanceFinding.ValueEquals(other.InstanceFinding)
            && StorageFinding.ValueEquals(other.StorageFinding)
            && InstanceFindingReasonCodes.ValueEquals(other.InstanceFindingReasonCodes)
            && CurrentInstancePerformanceRisk.ValueEquals(other.CurrentInstancePerformanceRisk)
            && CurrentStorageEstimatedMonthlyVolumeIoPsCostVariation.ValueEquals(
                other.CurrentStorageEstimatedMonthlyVolumeIoPsCostVariation)
            && StorageFindingReasonCodes.ValueEquals(other.StorageFindingReasonCodes)
            && InstanceRecommendationOptions.ValueEquals(other.InstanceRecommendationOptions)
            && StorageRecommendationOptions.ValueEquals(other.StorageRecommendationOptions)
            && UtilizationMetrics.ValueEquals(other.UtilizationMetrics)
            && EffectiveRecommendationPreferences.ValueEquals(other.EffectiveRecommendationPreferences)
            && LookbackPeriodInDays.ValueEquals(other.LookbackPeriodInDays)
            && LastRefreshTimestamp.ValueEquals(other.LastRefreshTimestamp)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceArn);
        hash.AddValue(AccountId);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(PromotionTier);
        hash.AddValue(CurrentDbInstanceClass);
        hash.AddValue(CurrentStorageConfiguration);
        hash.AddValue(DbClusterIdentifier);
        hash.AddValue(Idle);
        hash.AddValue(InstanceFinding);
        hash.AddValue(StorageFinding);
        hash.AddValue(InstanceFindingReasonCodes);
        hash.AddValue(CurrentInstancePerformanceRisk);
        hash.AddValue(CurrentStorageEstimatedMonthlyVolumeIoPsCostVariation);
        hash.AddValue(StorageFindingReasonCodes);
        hash.AddValue(InstanceRecommendationOptions);
        hash.AddValue(StorageRecommendationOptions);
        hash.AddValue(UtilizationMetrics);
        hash.AddValue(EffectiveRecommendationPreferences);
        hash.AddValue(LookbackPeriodInDays);
        hash.AddValue(LastRefreshTimestamp);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
