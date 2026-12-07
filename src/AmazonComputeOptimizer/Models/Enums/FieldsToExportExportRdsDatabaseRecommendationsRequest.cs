using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FieldsToExportExportRdsDatabaseRecommendationsRequest>))]
public sealed class FieldsToExportExportRdsDatabaseRecommendationsRequest : OpenStringEnum<FieldsToExportExportRdsDatabaseRecommendationsRequest>
{
    private FieldsToExportExportRdsDatabaseRecommendationsRequest(string value) : base(value)
    {
    }

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest ResourceArn = new("ResourceArn");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest AccountId = new("AccountId");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest Engine = new("Engine");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest EngineVersion = new("EngineVersion");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest Idle = new("Idle");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest MultiAzdbInstance = new(
        "MultiAZDBInstance");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest ClusterWriter = new("ClusterWriter");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest CurrentDbInstanceClass = new(
        "CurrentDBInstanceClass");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest CurrentStorageConfigurationStorageType = new(
        "CurrentStorageConfigurationStorageType");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest CurrentStorageConfigurationAllocatedStorage = new(
        "CurrentStorageConfigurationAllocatedStorage");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest CurrentStorageConfigurationMaxAllocatedStorage = new(
        "CurrentStorageConfigurationMaxAllocatedStorage");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest CurrentStorageConfigurationIops = new(
        "CurrentStorageConfigurationIOPS");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest CurrentStorageConfigurationStorageThroughput = new(
        "CurrentStorageConfigurationStorageThroughput");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest CurrentStorageEstimatedMonthlyVolumeIoPsCostVariation = new(
        "CurrentStorageEstimatedMonthlyVolumeIOPsCostVariation");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest CurrentInstanceOnDemandHourlyPrice = new(
        "CurrentInstanceOnDemandHourlyPrice");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest CurrentStorageOnDemandMonthlyPrice = new(
        "CurrentStorageOnDemandMonthlyPrice");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest LookbackPeriodInDays = new(
        "LookbackPeriodInDays");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest CurrentStorageEstimatedClusterInstanceOnDemandMonthlyCost = new(
        "CurrentStorageEstimatedClusterInstanceOnDemandMonthlyCost");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest CurrentStorageEstimatedClusterStorageOnDemandMonthlyCost = new(
        "CurrentStorageEstimatedClusterStorageOnDemandMonthlyCost");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest CurrentStorageEstimatedClusterStorageIoOnDemandMonthlyCost = new(
        "CurrentStorageEstimatedClusterStorageIOOnDemandMonthlyCost");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest CurrentInstancePerformanceRisk = new(
        "CurrentInstancePerformanceRisk");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsCpuMaximum = new(
        "UtilizationMetricsCpuMaximum");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsMemoryMaximum = new(
        "UtilizationMetricsMemoryMaximum");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsEbsVolumeStorageSpaceUtilizationMaximum = new(
        "UtilizationMetricsEBSVolumeStorageSpaceUtilizationMaximum");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsNetworkReceiveThroughputMaximum = new(
        "UtilizationMetricsNetworkReceiveThroughputMaximum");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsNetworkTransmitThroughputMaximum = new(
        "UtilizationMetricsNetworkTransmitThroughputMaximum");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsEbsVolumeReadIopsMaximum = new(
        "UtilizationMetricsEBSVolumeReadIOPSMaximum");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsEbsVolumeWriteIopsMaximum = new(
        "UtilizationMetricsEBSVolumeWriteIOPSMaximum");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsEbsVolumeReadThroughputMaximum = new(
        "UtilizationMetricsEBSVolumeReadThroughputMaximum");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsEbsVolumeWriteThroughputMaximum = new(
        "UtilizationMetricsEBSVolumeWriteThroughputMaximum");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsDatabaseConnectionsMaximum = new(
        "UtilizationMetricsDatabaseConnectionsMaximum");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsStorageNetworkReceiveThroughputMaximum = new(
        "UtilizationMetricsStorageNetworkReceiveThroughputMaximum");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsStorageNetworkTransmitThroughputMaximum = new(
        "UtilizationMetricsStorageNetworkTransmitThroughputMaximum");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsAuroraMemoryHealthStateMaximum = new(
        "UtilizationMetricsAuroraMemoryHealthStateMaximum");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsAuroraMemoryNumDeclinedSqlTotalMaximum = new(
        "UtilizationMetricsAuroraMemoryNumDeclinedSqlTotalMaximum");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsAuroraMemoryNumKillConnTotalMaximum = new(
        "UtilizationMetricsAuroraMemoryNumKillConnTotalMaximum");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsAuroraMemoryNumKillQueryTotalMaximum = new(
        "UtilizationMetricsAuroraMemoryNumKillQueryTotalMaximum");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsReadIopsEphemeralStorageMaximum = new(
        "UtilizationMetricsReadIOPSEphemeralStorageMaximum");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsWriteIopsEphemeralStorageMaximum = new(
        "UtilizationMetricsWriteIOPSEphemeralStorageMaximum");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsVolumeBytesUsedAverage = new(
        "UtilizationMetricsVolumeBytesUsedAverage");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsVolumeReadIoPsAverage = new(
        "UtilizationMetricsVolumeReadIOPsAverage");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest UtilizationMetricsVolumeWriteIoPsAverage = new(
        "UtilizationMetricsVolumeWriteIOPsAverage");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest InstanceFinding = new(
        "InstanceFinding");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest InstanceFindingReasonCodes = new(
        "InstanceFindingReasonCodes");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest StorageFinding = new("StorageFinding");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest StorageFindingReasonCodes = new(
        "StorageFindingReasonCodes");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest InstanceRecommendationOptionsDbInstanceClass = new(
        "InstanceRecommendationOptionsDBInstanceClass");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest InstanceRecommendationOptionsRank = new(
        "InstanceRecommendationOptionsRank");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest InstanceRecommendationOptionsPerformanceRisk = new(
        "InstanceRecommendationOptionsPerformanceRisk");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest InstanceRecommendationOptionsProjectedUtilizationMetricsCpuMaximum = new(
        "InstanceRecommendationOptionsProjectedUtilizationMetricsCpuMaximum");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest StorageRecommendationOptionsStorageType = new(
        "StorageRecommendationOptionsStorageType");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest StorageRecommendationOptionsAllocatedStorage = new(
        "StorageRecommendationOptionsAllocatedStorage");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest StorageRecommendationOptionsMaxAllocatedStorage = new(
        "StorageRecommendationOptionsMaxAllocatedStorage");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest StorageRecommendationOptionsIops = new(
        "StorageRecommendationOptionsIOPS");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest StorageRecommendationOptionsStorageThroughput = new(
        "StorageRecommendationOptionsStorageThroughput");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest StorageRecommendationOptionsRank = new(
        "StorageRecommendationOptionsRank");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest StorageRecommendationOptionsEstimatedMonthlyVolumeIoPsCostVariation = new(
        "StorageRecommendationOptionsEstimatedMonthlyVolumeIOPsCostVariation");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest InstanceRecommendationOptionsInstanceOnDemandHourlyPrice = new(
        "InstanceRecommendationOptionsInstanceOnDemandHourlyPrice");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest InstanceRecommendationOptionsSavingsOpportunityPercentage = new(
        "InstanceRecommendationOptionsSavingsOpportunityPercentage");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest InstanceRecommendationOptionsEstimatedMonthlySavingsCurrency = new(
        "InstanceRecommendationOptionsEstimatedMonthlySavingsCurrency");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest InstanceRecommendationOptionsEstimatedMonthlySavingsValue = new(
        "InstanceRecommendationOptionsEstimatedMonthlySavingsValue");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest InstanceRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage = new(
        "InstanceRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest InstanceRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts = new(
        "InstanceRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest InstanceRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts = new(
        "InstanceRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest StorageRecommendationOptionsOnDemandMonthlyPrice = new(
        "StorageRecommendationOptionsOnDemandMonthlyPrice");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest StorageRecommendationOptionsEstimatedClusterInstanceOnDemandMonthlyCost = new(
        "StorageRecommendationOptionsEstimatedClusterInstanceOnDemandMonthlyCost");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest StorageRecommendationOptionsEstimatedClusterStorageOnDemandMonthlyCost = new(
        "StorageRecommendationOptionsEstimatedClusterStorageOnDemandMonthlyCost");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest StorageRecommendationOptionsEstimatedClusterStorageIoOnDemandMonthlyCost = new(
        "StorageRecommendationOptionsEstimatedClusterStorageIOOnDemandMonthlyCost");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest StorageRecommendationOptionsSavingsOpportunityPercentage = new(
        "StorageRecommendationOptionsSavingsOpportunityPercentage");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest StorageRecommendationOptionsEstimatedMonthlySavingsCurrency = new(
        "StorageRecommendationOptionsEstimatedMonthlySavingsCurrency");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest StorageRecommendationOptionsEstimatedMonthlySavingsValue = new(
        "StorageRecommendationOptionsEstimatedMonthlySavingsValue");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest StorageRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage = new(
        "StorageRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest StorageRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts = new(
        "StorageRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest StorageRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts = new(
        "StorageRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest EffectiveRecommendationPreferencesCpuVendorArchitectures = new(
        "EffectiveRecommendationPreferencesCpuVendorArchitectures");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest EffectiveRecommendationPreferencesEnhancedInfrastructureMetrics = new(
        "EffectiveRecommendationPreferencesEnhancedInfrastructureMetrics");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest EffectiveRecommendationPreferencesLookBackPeriod = new(
        "EffectiveRecommendationPreferencesLookBackPeriod");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest EffectiveRecommendationPreferencesSavingsEstimationMode = new(
        "EffectiveRecommendationPreferencesSavingsEstimationMode");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest LastRefreshTimestamp = new(
        "LastRefreshTimestamp");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest Tags = new("Tags");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest DbClusterIdentifier = new(
        "DBClusterIdentifier");

    public static readonly FieldsToExportExportRdsDatabaseRecommendationsRequest PromotionTier = new("PromotionTier");

    public TResult Match<TResult>(Func<TResult> onResourceArn,
        Func<TResult> onAccountId,
        Func<TResult> onEngine,
        Func<TResult> onEngineVersion,
        Func<TResult> onIdle,
        Func<TResult> onMultiAzdbInstance,
        Func<TResult> onClusterWriter,
        Func<TResult> onCurrentDbInstanceClass,
        Func<TResult> onCurrentStorageConfigurationStorageType,
        Func<TResult> onCurrentStorageConfigurationAllocatedStorage,
        Func<TResult> onCurrentStorageConfigurationMaxAllocatedStorage,
        Func<TResult> onCurrentStorageConfigurationIops,
        Func<TResult> onCurrentStorageConfigurationStorageThroughput,
        Func<TResult> onCurrentStorageEstimatedMonthlyVolumeIoPsCostVariation,
        Func<TResult> onCurrentInstanceOnDemandHourlyPrice,
        Func<TResult> onCurrentStorageOnDemandMonthlyPrice,
        Func<TResult> onLookbackPeriodInDays,
        Func<TResult> onCurrentStorageEstimatedClusterInstanceOnDemandMonthlyCost,
        Func<TResult> onCurrentStorageEstimatedClusterStorageOnDemandMonthlyCost,
        Func<TResult> onCurrentStorageEstimatedClusterStorageIoOnDemandMonthlyCost,
        Func<TResult> onCurrentInstancePerformanceRisk,
        Func<TResult> onUtilizationMetricsCpuMaximum,
        Func<TResult> onUtilizationMetricsMemoryMaximum,
        Func<TResult> onUtilizationMetricsEbsVolumeStorageSpaceUtilizationMaximum,
        Func<TResult> onUtilizationMetricsNetworkReceiveThroughputMaximum,
        Func<TResult> onUtilizationMetricsNetworkTransmitThroughputMaximum,
        Func<TResult> onUtilizationMetricsEbsVolumeReadIopsMaximum,
        Func<TResult> onUtilizationMetricsEbsVolumeWriteIopsMaximum,
        Func<TResult> onUtilizationMetricsEbsVolumeReadThroughputMaximum,
        Func<TResult> onUtilizationMetricsEbsVolumeWriteThroughputMaximum,
        Func<TResult> onUtilizationMetricsDatabaseConnectionsMaximum,
        Func<TResult> onUtilizationMetricsStorageNetworkReceiveThroughputMaximum,
        Func<TResult> onUtilizationMetricsStorageNetworkTransmitThroughputMaximum,
        Func<TResult> onUtilizationMetricsAuroraMemoryHealthStateMaximum,
        Func<TResult> onUtilizationMetricsAuroraMemoryNumDeclinedSqlTotalMaximum,
        Func<TResult> onUtilizationMetricsAuroraMemoryNumKillConnTotalMaximum,
        Func<TResult> onUtilizationMetricsAuroraMemoryNumKillQueryTotalMaximum,
        Func<TResult> onUtilizationMetricsReadIopsEphemeralStorageMaximum,
        Func<TResult> onUtilizationMetricsWriteIopsEphemeralStorageMaximum,
        Func<TResult> onUtilizationMetricsVolumeBytesUsedAverage,
        Func<TResult> onUtilizationMetricsVolumeReadIoPsAverage,
        Func<TResult> onUtilizationMetricsVolumeWriteIoPsAverage,
        Func<TResult> onInstanceFinding,
        Func<TResult> onInstanceFindingReasonCodes,
        Func<TResult> onStorageFinding,
        Func<TResult> onStorageFindingReasonCodes,
        Func<TResult> onInstanceRecommendationOptionsDbInstanceClass,
        Func<TResult> onInstanceRecommendationOptionsRank,
        Func<TResult> onInstanceRecommendationOptionsPerformanceRisk,
        Func<TResult> onInstanceRecommendationOptionsProjectedUtilizationMetricsCpuMaximum,
        Func<TResult> onStorageRecommendationOptionsStorageType,
        Func<TResult> onStorageRecommendationOptionsAllocatedStorage,
        Func<TResult> onStorageRecommendationOptionsMaxAllocatedStorage,
        Func<TResult> onStorageRecommendationOptionsIops,
        Func<TResult> onStorageRecommendationOptionsStorageThroughput,
        Func<TResult> onStorageRecommendationOptionsRank,
        Func<TResult> onStorageRecommendationOptionsEstimatedMonthlyVolumeIoPsCostVariation,
        Func<TResult> onInstanceRecommendationOptionsInstanceOnDemandHourlyPrice,
        Func<TResult> onInstanceRecommendationOptionsSavingsOpportunityPercentage,
        Func<TResult> onInstanceRecommendationOptionsEstimatedMonthlySavingsCurrency,
        Func<TResult> onInstanceRecommendationOptionsEstimatedMonthlySavingsValue,
        Func<TResult> onInstanceRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage,
        Func<TResult> onInstanceRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts,
        Func<TResult> onInstanceRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts,
        Func<TResult> onStorageRecommendationOptionsOnDemandMonthlyPrice,
        Func<TResult> onStorageRecommendationOptionsEstimatedClusterInstanceOnDemandMonthlyCost,
        Func<TResult> onStorageRecommendationOptionsEstimatedClusterStorageOnDemandMonthlyCost,
        Func<TResult> onStorageRecommendationOptionsEstimatedClusterStorageIoOnDemandMonthlyCost,
        Func<TResult> onStorageRecommendationOptionsSavingsOpportunityPercentage,
        Func<TResult> onStorageRecommendationOptionsEstimatedMonthlySavingsCurrency,
        Func<TResult> onStorageRecommendationOptionsEstimatedMonthlySavingsValue,
        Func<TResult> onStorageRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage,
        Func<TResult> onStorageRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts,
        Func<TResult> onStorageRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts,
        Func<TResult> onEffectiveRecommendationPreferencesCpuVendorArchitectures,
        Func<TResult> onEffectiveRecommendationPreferencesEnhancedInfrastructureMetrics,
        Func<TResult> onEffectiveRecommendationPreferencesLookBackPeriod,
        Func<TResult> onEffectiveRecommendationPreferencesSavingsEstimationMode,
        Func<TResult> onLastRefreshTimestamp,
        Func<TResult> onTags,
        Func<TResult> onDbClusterIdentifier,
        Func<TResult> onPromotionTier,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ResourceArn => onResourceArn(),
            _ when this == AccountId => onAccountId(),
            _ when this == Engine => onEngine(),
            _ when this == EngineVersion => onEngineVersion(),
            _ when this == Idle => onIdle(),
            _ when this == MultiAzdbInstance => onMultiAzdbInstance(),
            _ when this == ClusterWriter => onClusterWriter(),
            _ when this == CurrentDbInstanceClass => onCurrentDbInstanceClass(),
            _ when this == CurrentStorageConfigurationStorageType => onCurrentStorageConfigurationStorageType(),
            _ when this ==
                CurrentStorageConfigurationAllocatedStorage => onCurrentStorageConfigurationAllocatedStorage(),
            _ when this ==
                CurrentStorageConfigurationMaxAllocatedStorage => onCurrentStorageConfigurationMaxAllocatedStorage(),
            _ when this == CurrentStorageConfigurationIops => onCurrentStorageConfigurationIops(),
            _ when this ==
                CurrentStorageConfigurationStorageThroughput => onCurrentStorageConfigurationStorageThroughput(),
            _ when this ==
                CurrentStorageEstimatedMonthlyVolumeIoPsCostVariation => onCurrentStorageEstimatedMonthlyVolumeIoPsCostVariation(),
            _ when this == CurrentInstanceOnDemandHourlyPrice => onCurrentInstanceOnDemandHourlyPrice(),
            _ when this == CurrentStorageOnDemandMonthlyPrice => onCurrentStorageOnDemandMonthlyPrice(),
            _ when this == LookbackPeriodInDays => onLookbackPeriodInDays(),
            _ when this ==
                CurrentStorageEstimatedClusterInstanceOnDemandMonthlyCost => onCurrentStorageEstimatedClusterInstanceOnDemandMonthlyCost(),
            _ when this ==
                CurrentStorageEstimatedClusterStorageOnDemandMonthlyCost => onCurrentStorageEstimatedClusterStorageOnDemandMonthlyCost(),
            _ when this ==
                CurrentStorageEstimatedClusterStorageIoOnDemandMonthlyCost => onCurrentStorageEstimatedClusterStorageIoOnDemandMonthlyCost(),
            _ when this == CurrentInstancePerformanceRisk => onCurrentInstancePerformanceRisk(),
            _ when this == UtilizationMetricsCpuMaximum => onUtilizationMetricsCpuMaximum(),
            _ when this == UtilizationMetricsMemoryMaximum => onUtilizationMetricsMemoryMaximum(),
            _ when this ==
                UtilizationMetricsEbsVolumeStorageSpaceUtilizationMaximum => onUtilizationMetricsEbsVolumeStorageSpaceUtilizationMaximum(),
            _ when this ==
                UtilizationMetricsNetworkReceiveThroughputMaximum => onUtilizationMetricsNetworkReceiveThroughputMaximum(),
            _ when this ==
                UtilizationMetricsNetworkTransmitThroughputMaximum => onUtilizationMetricsNetworkTransmitThroughputMaximum(),
            _ when this == UtilizationMetricsEbsVolumeReadIopsMaximum => onUtilizationMetricsEbsVolumeReadIopsMaximum(),
            _ when this ==
                UtilizationMetricsEbsVolumeWriteIopsMaximum => onUtilizationMetricsEbsVolumeWriteIopsMaximum(),
            _ when this ==
                UtilizationMetricsEbsVolumeReadThroughputMaximum => onUtilizationMetricsEbsVolumeReadThroughputMaximum(),
            _ when this ==
                UtilizationMetricsEbsVolumeWriteThroughputMaximum => onUtilizationMetricsEbsVolumeWriteThroughputMaximum(),
            _ when this ==
                UtilizationMetricsDatabaseConnectionsMaximum => onUtilizationMetricsDatabaseConnectionsMaximum(),
            _ when this ==
                UtilizationMetricsStorageNetworkReceiveThroughputMaximum => onUtilizationMetricsStorageNetworkReceiveThroughputMaximum(),
            _ when this ==
                UtilizationMetricsStorageNetworkTransmitThroughputMaximum => onUtilizationMetricsStorageNetworkTransmitThroughputMaximum(),
            _ when this ==
                UtilizationMetricsAuroraMemoryHealthStateMaximum => onUtilizationMetricsAuroraMemoryHealthStateMaximum(),
            _ when this ==
                UtilizationMetricsAuroraMemoryNumDeclinedSqlTotalMaximum => onUtilizationMetricsAuroraMemoryNumDeclinedSqlTotalMaximum(),
            _ when this ==
                UtilizationMetricsAuroraMemoryNumKillConnTotalMaximum => onUtilizationMetricsAuroraMemoryNumKillConnTotalMaximum(),
            _ when this ==
                UtilizationMetricsAuroraMemoryNumKillQueryTotalMaximum => onUtilizationMetricsAuroraMemoryNumKillQueryTotalMaximum(),
            _ when this ==
                UtilizationMetricsReadIopsEphemeralStorageMaximum => onUtilizationMetricsReadIopsEphemeralStorageMaximum(),
            _ when this ==
                UtilizationMetricsWriteIopsEphemeralStorageMaximum => onUtilizationMetricsWriteIopsEphemeralStorageMaximum(),
            _ when this == UtilizationMetricsVolumeBytesUsedAverage => onUtilizationMetricsVolumeBytesUsedAverage(),
            _ when this == UtilizationMetricsVolumeReadIoPsAverage => onUtilizationMetricsVolumeReadIoPsAverage(),
            _ when this == UtilizationMetricsVolumeWriteIoPsAverage => onUtilizationMetricsVolumeWriteIoPsAverage(),
            _ when this == InstanceFinding => onInstanceFinding(),
            _ when this == InstanceFindingReasonCodes => onInstanceFindingReasonCodes(),
            _ when this == StorageFinding => onStorageFinding(),
            _ when this == StorageFindingReasonCodes => onStorageFindingReasonCodes(),
            _ when this ==
                InstanceRecommendationOptionsDbInstanceClass => onInstanceRecommendationOptionsDbInstanceClass(),
            _ when this == InstanceRecommendationOptionsRank => onInstanceRecommendationOptionsRank(),
            _ when this ==
                InstanceRecommendationOptionsPerformanceRisk => onInstanceRecommendationOptionsPerformanceRisk(),
            _ when this ==
                InstanceRecommendationOptionsProjectedUtilizationMetricsCpuMaximum => onInstanceRecommendationOptionsProjectedUtilizationMetricsCpuMaximum(),
            _ when this == StorageRecommendationOptionsStorageType => onStorageRecommendationOptionsStorageType(),
            _ when this ==
                StorageRecommendationOptionsAllocatedStorage => onStorageRecommendationOptionsAllocatedStorage(),
            _ when this ==
                StorageRecommendationOptionsMaxAllocatedStorage => onStorageRecommendationOptionsMaxAllocatedStorage(),
            _ when this == StorageRecommendationOptionsIops => onStorageRecommendationOptionsIops(),
            _ when this ==
                StorageRecommendationOptionsStorageThroughput => onStorageRecommendationOptionsStorageThroughput(),
            _ when this == StorageRecommendationOptionsRank => onStorageRecommendationOptionsRank(),
            _ when this ==
                StorageRecommendationOptionsEstimatedMonthlyVolumeIoPsCostVariation => onStorageRecommendationOptionsEstimatedMonthlyVolumeIoPsCostVariation(),
            _ when this ==
                InstanceRecommendationOptionsInstanceOnDemandHourlyPrice => onInstanceRecommendationOptionsInstanceOnDemandHourlyPrice(),
            _ when this ==
                InstanceRecommendationOptionsSavingsOpportunityPercentage => onInstanceRecommendationOptionsSavingsOpportunityPercentage(),
            _ when this ==
                InstanceRecommendationOptionsEstimatedMonthlySavingsCurrency => onInstanceRecommendationOptionsEstimatedMonthlySavingsCurrency(),
            _ when this ==
                InstanceRecommendationOptionsEstimatedMonthlySavingsValue => onInstanceRecommendationOptionsEstimatedMonthlySavingsValue(),
            _ when this ==
                InstanceRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage => onInstanceRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage(),
            _ when this ==
                InstanceRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts => onInstanceRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts(),
            _ when this ==
                InstanceRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts => onInstanceRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts(),
            _ when this ==
                StorageRecommendationOptionsOnDemandMonthlyPrice => onStorageRecommendationOptionsOnDemandMonthlyPrice(),
            _ when this ==
                StorageRecommendationOptionsEstimatedClusterInstanceOnDemandMonthlyCost => onStorageRecommendationOptionsEstimatedClusterInstanceOnDemandMonthlyCost(),
            _ when this ==
                StorageRecommendationOptionsEstimatedClusterStorageOnDemandMonthlyCost => onStorageRecommendationOptionsEstimatedClusterStorageOnDemandMonthlyCost(),
            _ when this ==
                StorageRecommendationOptionsEstimatedClusterStorageIoOnDemandMonthlyCost => onStorageRecommendationOptionsEstimatedClusterStorageIoOnDemandMonthlyCost(),
            _ when this ==
                StorageRecommendationOptionsSavingsOpportunityPercentage => onStorageRecommendationOptionsSavingsOpportunityPercentage(),
            _ when this ==
                StorageRecommendationOptionsEstimatedMonthlySavingsCurrency => onStorageRecommendationOptionsEstimatedMonthlySavingsCurrency(),
            _ when this ==
                StorageRecommendationOptionsEstimatedMonthlySavingsValue => onStorageRecommendationOptionsEstimatedMonthlySavingsValue(),
            _ when this ==
                StorageRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage => onStorageRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage(),
            _ when this ==
                StorageRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts => onStorageRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts(),
            _ when this ==
                StorageRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts => onStorageRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts(),
            _ when this ==
                EffectiveRecommendationPreferencesCpuVendorArchitectures => onEffectiveRecommendationPreferencesCpuVendorArchitectures(),
            _ when this ==
                EffectiveRecommendationPreferencesEnhancedInfrastructureMetrics => onEffectiveRecommendationPreferencesEnhancedInfrastructureMetrics(),
            _ when this ==
                EffectiveRecommendationPreferencesLookBackPeriod => onEffectiveRecommendationPreferencesLookBackPeriod(),
            _ when this ==
                EffectiveRecommendationPreferencesSavingsEstimationMode => onEffectiveRecommendationPreferencesSavingsEstimationMode(),
            _ when this == LastRefreshTimestamp => onLastRefreshTimestamp(),
            _ when this == Tags => onTags(),
            _ when this == DbClusterIdentifier => onDbClusterIdentifier(),
            _ when this == PromotionTier => onPromotionTier(),
            _ => otherwise(Value)
        };

    public void Match(Action onResourceArn,
        Action onAccountId,
        Action onEngine,
        Action onEngineVersion,
        Action onIdle,
        Action onMultiAzdbInstance,
        Action onClusterWriter,
        Action onCurrentDbInstanceClass,
        Action onCurrentStorageConfigurationStorageType,
        Action onCurrentStorageConfigurationAllocatedStorage,
        Action onCurrentStorageConfigurationMaxAllocatedStorage,
        Action onCurrentStorageConfigurationIops,
        Action onCurrentStorageConfigurationStorageThroughput,
        Action onCurrentStorageEstimatedMonthlyVolumeIoPsCostVariation,
        Action onCurrentInstanceOnDemandHourlyPrice,
        Action onCurrentStorageOnDemandMonthlyPrice,
        Action onLookbackPeriodInDays,
        Action onCurrentStorageEstimatedClusterInstanceOnDemandMonthlyCost,
        Action onCurrentStorageEstimatedClusterStorageOnDemandMonthlyCost,
        Action onCurrentStorageEstimatedClusterStorageIoOnDemandMonthlyCost,
        Action onCurrentInstancePerformanceRisk,
        Action onUtilizationMetricsCpuMaximum,
        Action onUtilizationMetricsMemoryMaximum,
        Action onUtilizationMetricsEbsVolumeStorageSpaceUtilizationMaximum,
        Action onUtilizationMetricsNetworkReceiveThroughputMaximum,
        Action onUtilizationMetricsNetworkTransmitThroughputMaximum,
        Action onUtilizationMetricsEbsVolumeReadIopsMaximum,
        Action onUtilizationMetricsEbsVolumeWriteIopsMaximum,
        Action onUtilizationMetricsEbsVolumeReadThroughputMaximum,
        Action onUtilizationMetricsEbsVolumeWriteThroughputMaximum,
        Action onUtilizationMetricsDatabaseConnectionsMaximum,
        Action onUtilizationMetricsStorageNetworkReceiveThroughputMaximum,
        Action onUtilizationMetricsStorageNetworkTransmitThroughputMaximum,
        Action onUtilizationMetricsAuroraMemoryHealthStateMaximum,
        Action onUtilizationMetricsAuroraMemoryNumDeclinedSqlTotalMaximum,
        Action onUtilizationMetricsAuroraMemoryNumKillConnTotalMaximum,
        Action onUtilizationMetricsAuroraMemoryNumKillQueryTotalMaximum,
        Action onUtilizationMetricsReadIopsEphemeralStorageMaximum,
        Action onUtilizationMetricsWriteIopsEphemeralStorageMaximum,
        Action onUtilizationMetricsVolumeBytesUsedAverage,
        Action onUtilizationMetricsVolumeReadIoPsAverage,
        Action onUtilizationMetricsVolumeWriteIoPsAverage,
        Action onInstanceFinding,
        Action onInstanceFindingReasonCodes,
        Action onStorageFinding,
        Action onStorageFindingReasonCodes,
        Action onInstanceRecommendationOptionsDbInstanceClass,
        Action onInstanceRecommendationOptionsRank,
        Action onInstanceRecommendationOptionsPerformanceRisk,
        Action onInstanceRecommendationOptionsProjectedUtilizationMetricsCpuMaximum,
        Action onStorageRecommendationOptionsStorageType,
        Action onStorageRecommendationOptionsAllocatedStorage,
        Action onStorageRecommendationOptionsMaxAllocatedStorage,
        Action onStorageRecommendationOptionsIops,
        Action onStorageRecommendationOptionsStorageThroughput,
        Action onStorageRecommendationOptionsRank,
        Action onStorageRecommendationOptionsEstimatedMonthlyVolumeIoPsCostVariation,
        Action onInstanceRecommendationOptionsInstanceOnDemandHourlyPrice,
        Action onInstanceRecommendationOptionsSavingsOpportunityPercentage,
        Action onInstanceRecommendationOptionsEstimatedMonthlySavingsCurrency,
        Action onInstanceRecommendationOptionsEstimatedMonthlySavingsValue,
        Action onInstanceRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage,
        Action onInstanceRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts,
        Action onInstanceRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts,
        Action onStorageRecommendationOptionsOnDemandMonthlyPrice,
        Action onStorageRecommendationOptionsEstimatedClusterInstanceOnDemandMonthlyCost,
        Action onStorageRecommendationOptionsEstimatedClusterStorageOnDemandMonthlyCost,
        Action onStorageRecommendationOptionsEstimatedClusterStorageIoOnDemandMonthlyCost,
        Action onStorageRecommendationOptionsSavingsOpportunityPercentage,
        Action onStorageRecommendationOptionsEstimatedMonthlySavingsCurrency,
        Action onStorageRecommendationOptionsEstimatedMonthlySavingsValue,
        Action onStorageRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage,
        Action onStorageRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts,
        Action onStorageRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts,
        Action onEffectiveRecommendationPreferencesCpuVendorArchitectures,
        Action onEffectiveRecommendationPreferencesEnhancedInfrastructureMetrics,
        Action onEffectiveRecommendationPreferencesLookBackPeriod,
        Action onEffectiveRecommendationPreferencesSavingsEstimationMode,
        Action onLastRefreshTimestamp,
        Action onTags,
        Action onDbClusterIdentifier,
        Action onPromotionTier,
        Action<string> otherwise)
    {
        if (this == ResourceArn) onResourceArn();
        else if (this == AccountId) onAccountId();
        else if (this == Engine) onEngine();
        else if (this == EngineVersion) onEngineVersion();
        else if (this == Idle) onIdle();
        else if (this == MultiAzdbInstance) onMultiAzdbInstance();
        else if (this == ClusterWriter) onClusterWriter();
        else if (this == CurrentDbInstanceClass) onCurrentDbInstanceClass();
        else if (this == CurrentStorageConfigurationStorageType) onCurrentStorageConfigurationStorageType();
        else if (this == CurrentStorageConfigurationAllocatedStorage) onCurrentStorageConfigurationAllocatedStorage();
        else if (this ==
            CurrentStorageConfigurationMaxAllocatedStorage) onCurrentStorageConfigurationMaxAllocatedStorage();
        else if (this == CurrentStorageConfigurationIops) onCurrentStorageConfigurationIops();
        else if (this == CurrentStorageConfigurationStorageThroughput) onCurrentStorageConfigurationStorageThroughput();
        else if (this ==
            CurrentStorageEstimatedMonthlyVolumeIoPsCostVariation) onCurrentStorageEstimatedMonthlyVolumeIoPsCostVariation();
        else if (this == CurrentInstanceOnDemandHourlyPrice) onCurrentInstanceOnDemandHourlyPrice();
        else if (this == CurrentStorageOnDemandMonthlyPrice) onCurrentStorageOnDemandMonthlyPrice();
        else if (this == LookbackPeriodInDays) onLookbackPeriodInDays();
        else if (this ==
            CurrentStorageEstimatedClusterInstanceOnDemandMonthlyCost) onCurrentStorageEstimatedClusterInstanceOnDemandMonthlyCost();
        else if (this ==
            CurrentStorageEstimatedClusterStorageOnDemandMonthlyCost) onCurrentStorageEstimatedClusterStorageOnDemandMonthlyCost();
        else if (this ==
            CurrentStorageEstimatedClusterStorageIoOnDemandMonthlyCost) onCurrentStorageEstimatedClusterStorageIoOnDemandMonthlyCost();
        else if (this == CurrentInstancePerformanceRisk) onCurrentInstancePerformanceRisk();
        else if (this == UtilizationMetricsCpuMaximum) onUtilizationMetricsCpuMaximum();
        else if (this == UtilizationMetricsMemoryMaximum) onUtilizationMetricsMemoryMaximum();
        else if (this ==
            UtilizationMetricsEbsVolumeStorageSpaceUtilizationMaximum) onUtilizationMetricsEbsVolumeStorageSpaceUtilizationMaximum();
        else if (this ==
            UtilizationMetricsNetworkReceiveThroughputMaximum) onUtilizationMetricsNetworkReceiveThroughputMaximum();
        else if (this ==
            UtilizationMetricsNetworkTransmitThroughputMaximum) onUtilizationMetricsNetworkTransmitThroughputMaximum();
        else if (this == UtilizationMetricsEbsVolumeReadIopsMaximum) onUtilizationMetricsEbsVolumeReadIopsMaximum();
        else if (this == UtilizationMetricsEbsVolumeWriteIopsMaximum) onUtilizationMetricsEbsVolumeWriteIopsMaximum();
        else if (this ==
            UtilizationMetricsEbsVolumeReadThroughputMaximum) onUtilizationMetricsEbsVolumeReadThroughputMaximum();
        else if (this ==
            UtilizationMetricsEbsVolumeWriteThroughputMaximum) onUtilizationMetricsEbsVolumeWriteThroughputMaximum();
        else if (this == UtilizationMetricsDatabaseConnectionsMaximum) onUtilizationMetricsDatabaseConnectionsMaximum();
        else if (this ==
            UtilizationMetricsStorageNetworkReceiveThroughputMaximum) onUtilizationMetricsStorageNetworkReceiveThroughputMaximum();
        else if (this ==
            UtilizationMetricsStorageNetworkTransmitThroughputMaximum) onUtilizationMetricsStorageNetworkTransmitThroughputMaximum();
        else if (this ==
            UtilizationMetricsAuroraMemoryHealthStateMaximum) onUtilizationMetricsAuroraMemoryHealthStateMaximum();
        else if (this ==
            UtilizationMetricsAuroraMemoryNumDeclinedSqlTotalMaximum) onUtilizationMetricsAuroraMemoryNumDeclinedSqlTotalMaximum();
        else if (this ==
            UtilizationMetricsAuroraMemoryNumKillConnTotalMaximum) onUtilizationMetricsAuroraMemoryNumKillConnTotalMaximum();
        else if (this ==
            UtilizationMetricsAuroraMemoryNumKillQueryTotalMaximum) onUtilizationMetricsAuroraMemoryNumKillQueryTotalMaximum();
        else if (this ==
            UtilizationMetricsReadIopsEphemeralStorageMaximum) onUtilizationMetricsReadIopsEphemeralStorageMaximum();
        else if (this ==
            UtilizationMetricsWriteIopsEphemeralStorageMaximum) onUtilizationMetricsWriteIopsEphemeralStorageMaximum();
        else if (this == UtilizationMetricsVolumeBytesUsedAverage) onUtilizationMetricsVolumeBytesUsedAverage();
        else if (this == UtilizationMetricsVolumeReadIoPsAverage) onUtilizationMetricsVolumeReadIoPsAverage();
        else if (this == UtilizationMetricsVolumeWriteIoPsAverage) onUtilizationMetricsVolumeWriteIoPsAverage();
        else if (this == InstanceFinding) onInstanceFinding();
        else if (this == InstanceFindingReasonCodes) onInstanceFindingReasonCodes();
        else if (this == StorageFinding) onStorageFinding();
        else if (this == StorageFindingReasonCodes) onStorageFindingReasonCodes();
        else if (this == InstanceRecommendationOptionsDbInstanceClass) onInstanceRecommendationOptionsDbInstanceClass();
        else if (this == InstanceRecommendationOptionsRank) onInstanceRecommendationOptionsRank();
        else if (this == InstanceRecommendationOptionsPerformanceRisk) onInstanceRecommendationOptionsPerformanceRisk();
        else if (this ==
            InstanceRecommendationOptionsProjectedUtilizationMetricsCpuMaximum) onInstanceRecommendationOptionsProjectedUtilizationMetricsCpuMaximum();
        else if (this == StorageRecommendationOptionsStorageType) onStorageRecommendationOptionsStorageType();
        else if (this == StorageRecommendationOptionsAllocatedStorage) onStorageRecommendationOptionsAllocatedStorage();
        else if (this ==
            StorageRecommendationOptionsMaxAllocatedStorage) onStorageRecommendationOptionsMaxAllocatedStorage();
        else if (this == StorageRecommendationOptionsIops) onStorageRecommendationOptionsIops();
        else if (this ==
            StorageRecommendationOptionsStorageThroughput) onStorageRecommendationOptionsStorageThroughput();
        else if (this == StorageRecommendationOptionsRank) onStorageRecommendationOptionsRank();
        else if (this ==
            StorageRecommendationOptionsEstimatedMonthlyVolumeIoPsCostVariation) onStorageRecommendationOptionsEstimatedMonthlyVolumeIoPsCostVariation();
        else if (this ==
            InstanceRecommendationOptionsInstanceOnDemandHourlyPrice) onInstanceRecommendationOptionsInstanceOnDemandHourlyPrice();
        else if (this ==
            InstanceRecommendationOptionsSavingsOpportunityPercentage) onInstanceRecommendationOptionsSavingsOpportunityPercentage();
        else if (this ==
            InstanceRecommendationOptionsEstimatedMonthlySavingsCurrency) onInstanceRecommendationOptionsEstimatedMonthlySavingsCurrency();
        else if (this ==
            InstanceRecommendationOptionsEstimatedMonthlySavingsValue) onInstanceRecommendationOptionsEstimatedMonthlySavingsValue();
        else if (this ==
            InstanceRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage) onInstanceRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage();
        else if (this ==
            InstanceRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts) onInstanceRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts();
        else if (this ==
            InstanceRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts) onInstanceRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts();
        else if (this ==
            StorageRecommendationOptionsOnDemandMonthlyPrice) onStorageRecommendationOptionsOnDemandMonthlyPrice();
        else if (this ==
            StorageRecommendationOptionsEstimatedClusterInstanceOnDemandMonthlyCost) onStorageRecommendationOptionsEstimatedClusterInstanceOnDemandMonthlyCost();
        else if (this ==
            StorageRecommendationOptionsEstimatedClusterStorageOnDemandMonthlyCost) onStorageRecommendationOptionsEstimatedClusterStorageOnDemandMonthlyCost();
        else if (this ==
            StorageRecommendationOptionsEstimatedClusterStorageIoOnDemandMonthlyCost) onStorageRecommendationOptionsEstimatedClusterStorageIoOnDemandMonthlyCost();
        else if (this ==
            StorageRecommendationOptionsSavingsOpportunityPercentage) onStorageRecommendationOptionsSavingsOpportunityPercentage();
        else if (this ==
            StorageRecommendationOptionsEstimatedMonthlySavingsCurrency) onStorageRecommendationOptionsEstimatedMonthlySavingsCurrency();
        else if (this ==
            StorageRecommendationOptionsEstimatedMonthlySavingsValue) onStorageRecommendationOptionsEstimatedMonthlySavingsValue();
        else if (this ==
            StorageRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage) onStorageRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage();
        else if (this ==
            StorageRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts) onStorageRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts();
        else if (this ==
            StorageRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts) onStorageRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts();
        else if (this ==
            EffectiveRecommendationPreferencesCpuVendorArchitectures) onEffectiveRecommendationPreferencesCpuVendorArchitectures();
        else if (this ==
            EffectiveRecommendationPreferencesEnhancedInfrastructureMetrics) onEffectiveRecommendationPreferencesEnhancedInfrastructureMetrics();
        else if (this ==
            EffectiveRecommendationPreferencesLookBackPeriod) onEffectiveRecommendationPreferencesLookBackPeriod();
        else if (this ==
            EffectiveRecommendationPreferencesSavingsEstimationMode) onEffectiveRecommendationPreferencesSavingsEstimationMode();
        else if (this == LastRefreshTimestamp) onLastRefreshTimestamp();
        else if (this == Tags) onTags();
        else if (this == DbClusterIdentifier) onDbClusterIdentifier();
        else if (this == PromotionTier) onPromotionTier();
        else otherwise(Value);
    }
}
