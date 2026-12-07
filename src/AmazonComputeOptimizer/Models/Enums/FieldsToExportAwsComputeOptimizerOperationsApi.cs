using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FieldsToExportAwsComputeOptimizerOperationsApi>))]
public sealed class FieldsToExportAwsComputeOptimizerOperationsApi : OpenStringEnum<FieldsToExportAwsComputeOptimizerOperationsApi>
{
    private FieldsToExportAwsComputeOptimizerOperationsApi(string value) : base(value)
    {
    }

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi AccountId = new("AccountId");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi ResourceArn = new("ResourceArn");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi ResourceId = new("ResourceId");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi ResourceType = new("ResourceType");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi LastRefreshTimestamp = new(
        "LastRefreshTimestamp");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi LookbackPeriodInDays = new(
        "LookbackPeriodInDays");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi SavingsOpportunity = new(
        "SavingsOpportunity");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi SavingsOpportunityAfterDiscount = new(
        "SavingsOpportunityAfterDiscount");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsCpuMaximum = new(
        "UtilizationMetricsCpuMaximum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsMemoryMaximum = new(
        "UtilizationMetricsMemoryMaximum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsNetworkOutBytesPerSecondMaximum = new(
        "UtilizationMetricsNetworkOutBytesPerSecondMaximum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsNetworkInBytesPerSecondMaximum = new(
        "UtilizationMetricsNetworkInBytesPerSecondMaximum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsDatabaseConnectionsMaximum = new(
        "UtilizationMetricsDatabaseConnectionsMaximum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsEbsVolumeReadIopsMaximum = new(
        "UtilizationMetricsEBSVolumeReadIOPSMaximum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsEbsVolumeWriteIopsMaximum = new(
        "UtilizationMetricsEBSVolumeWriteIOPSMaximum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsVolumeReadOpsPerSecondMaximum = new(
        "UtilizationMetricsVolumeReadOpsPerSecondMaximum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsVolumeWriteOpsPerSecondMaximum = new(
        "UtilizationMetricsVolumeWriteOpsPerSecondMaximum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsActiveConnectionCountMaximum = new(
        "UtilizationMetricsActiveConnectionCountMaximum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsPacketsInFromSourceMaximum = new(
        "UtilizationMetricsPacketsInFromSourceMaximum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsPacketsInFromDestinationMaximum = new(
        "UtilizationMetricsPacketsInFromDestinationMaximum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsConsumedReadCapacityUnitsSum = new(
        "UtilizationMetricsConsumedReadCapacityUnitsSum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsConsumedWriteCapacityUnitsSum = new(
        "UtilizationMetricsConsumedWriteCapacityUnitsSum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsNewConnectionsSum = new(
        "UtilizationMetricsNewConnectionsSum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsEngineCpuUtilizationMaximum = new(
        "UtilizationMetricsEngineCPUUtilizationMaximum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsCacheHitsSum = new(
        "UtilizationMetricsCacheHitsSum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsCacheMissesSum = new(
        "UtilizationMetricsCacheMissesSum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsKeyspaceHitsSum = new(
        "UtilizationMetricsKeyspaceHitsSum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsKeyspaceMissesSum = new(
        "UtilizationMetricsKeyspaceMissesSum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsIsIdleMinimum = new(
        "UtilizationMetricsIsIdleMinimum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsUserConnectedSum = new(
        "UtilizationMetricsUserConnectedSum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsInvocationsSum = new(
        "UtilizationMetricsInvocationsSum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsGetTypeCmdsSum = new(
        "UtilizationMetricsGetTypeCmdsSum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsSetTypeCmdsSum = new(
        "UtilizationMetricsSetTypeCmdsSum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsElastiCacheProcessingUnitsSum = new(
        "UtilizationMetricsElastiCacheProcessingUnitsSum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsCurrConnectionsSum = new(
        "UtilizationMetricsCurrConnectionsSum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi UtilizationMetricsDatabaseConnectionsSum = new(
        "UtilizationMetricsDatabaseConnectionsSum");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi Finding = new("Finding");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi FindingDescription = new(
        "FindingDescription");

    public static readonly FieldsToExportAwsComputeOptimizerOperationsApi Tags = new("Tags");

    public TResult Match<TResult>(Func<TResult> onAccountId,
        Func<TResult> onResourceArn,
        Func<TResult> onResourceId,
        Func<TResult> onResourceType,
        Func<TResult> onLastRefreshTimestamp,
        Func<TResult> onLookbackPeriodInDays,
        Func<TResult> onSavingsOpportunity,
        Func<TResult> onSavingsOpportunityAfterDiscount,
        Func<TResult> onUtilizationMetricsCpuMaximum,
        Func<TResult> onUtilizationMetricsMemoryMaximum,
        Func<TResult> onUtilizationMetricsNetworkOutBytesPerSecondMaximum,
        Func<TResult> onUtilizationMetricsNetworkInBytesPerSecondMaximum,
        Func<TResult> onUtilizationMetricsDatabaseConnectionsMaximum,
        Func<TResult> onUtilizationMetricsEbsVolumeReadIopsMaximum,
        Func<TResult> onUtilizationMetricsEbsVolumeWriteIopsMaximum,
        Func<TResult> onUtilizationMetricsVolumeReadOpsPerSecondMaximum,
        Func<TResult> onUtilizationMetricsVolumeWriteOpsPerSecondMaximum,
        Func<TResult> onUtilizationMetricsActiveConnectionCountMaximum,
        Func<TResult> onUtilizationMetricsPacketsInFromSourceMaximum,
        Func<TResult> onUtilizationMetricsPacketsInFromDestinationMaximum,
        Func<TResult> onUtilizationMetricsConsumedReadCapacityUnitsSum,
        Func<TResult> onUtilizationMetricsConsumedWriteCapacityUnitsSum,
        Func<TResult> onUtilizationMetricsNewConnectionsSum,
        Func<TResult> onUtilizationMetricsEngineCpuUtilizationMaximum,
        Func<TResult> onUtilizationMetricsCacheHitsSum,
        Func<TResult> onUtilizationMetricsCacheMissesSum,
        Func<TResult> onUtilizationMetricsKeyspaceHitsSum,
        Func<TResult> onUtilizationMetricsKeyspaceMissesSum,
        Func<TResult> onUtilizationMetricsIsIdleMinimum,
        Func<TResult> onUtilizationMetricsUserConnectedSum,
        Func<TResult> onUtilizationMetricsInvocationsSum,
        Func<TResult> onUtilizationMetricsGetTypeCmdsSum,
        Func<TResult> onUtilizationMetricsSetTypeCmdsSum,
        Func<TResult> onUtilizationMetricsElastiCacheProcessingUnitsSum,
        Func<TResult> onUtilizationMetricsCurrConnectionsSum,
        Func<TResult> onUtilizationMetricsDatabaseConnectionsSum,
        Func<TResult> onFinding,
        Func<TResult> onFindingDescription,
        Func<TResult> onTags,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountId => onAccountId(),
            _ when this == ResourceArn => onResourceArn(),
            _ when this == ResourceId => onResourceId(),
            _ when this == ResourceType => onResourceType(),
            _ when this == LastRefreshTimestamp => onLastRefreshTimestamp(),
            _ when this == LookbackPeriodInDays => onLookbackPeriodInDays(),
            _ when this == SavingsOpportunity => onSavingsOpportunity(),
            _ when this == SavingsOpportunityAfterDiscount => onSavingsOpportunityAfterDiscount(),
            _ when this == UtilizationMetricsCpuMaximum => onUtilizationMetricsCpuMaximum(),
            _ when this == UtilizationMetricsMemoryMaximum => onUtilizationMetricsMemoryMaximum(),
            _ when this ==
                UtilizationMetricsNetworkOutBytesPerSecondMaximum => onUtilizationMetricsNetworkOutBytesPerSecondMaximum(),
            _ when this ==
                UtilizationMetricsNetworkInBytesPerSecondMaximum => onUtilizationMetricsNetworkInBytesPerSecondMaximum(),
            _ when this ==
                UtilizationMetricsDatabaseConnectionsMaximum => onUtilizationMetricsDatabaseConnectionsMaximum(),
            _ when this == UtilizationMetricsEbsVolumeReadIopsMaximum => onUtilizationMetricsEbsVolumeReadIopsMaximum(),
            _ when this ==
                UtilizationMetricsEbsVolumeWriteIopsMaximum => onUtilizationMetricsEbsVolumeWriteIopsMaximum(),
            _ when this ==
                UtilizationMetricsVolumeReadOpsPerSecondMaximum => onUtilizationMetricsVolumeReadOpsPerSecondMaximum(),
            _ when this ==
                UtilizationMetricsVolumeWriteOpsPerSecondMaximum => onUtilizationMetricsVolumeWriteOpsPerSecondMaximum(),
            _ when this ==
                UtilizationMetricsActiveConnectionCountMaximum => onUtilizationMetricsActiveConnectionCountMaximum(),
            _ when this ==
                UtilizationMetricsPacketsInFromSourceMaximum => onUtilizationMetricsPacketsInFromSourceMaximum(),
            _ when this ==
                UtilizationMetricsPacketsInFromDestinationMaximum => onUtilizationMetricsPacketsInFromDestinationMaximum(),
            _ when this ==
                UtilizationMetricsConsumedReadCapacityUnitsSum => onUtilizationMetricsConsumedReadCapacityUnitsSum(),
            _ when this ==
                UtilizationMetricsConsumedWriteCapacityUnitsSum => onUtilizationMetricsConsumedWriteCapacityUnitsSum(),
            _ when this == UtilizationMetricsNewConnectionsSum => onUtilizationMetricsNewConnectionsSum(),
            _ when this ==
                UtilizationMetricsEngineCpuUtilizationMaximum => onUtilizationMetricsEngineCpuUtilizationMaximum(),
            _ when this == UtilizationMetricsCacheHitsSum => onUtilizationMetricsCacheHitsSum(),
            _ when this == UtilizationMetricsCacheMissesSum => onUtilizationMetricsCacheMissesSum(),
            _ when this == UtilizationMetricsKeyspaceHitsSum => onUtilizationMetricsKeyspaceHitsSum(),
            _ when this == UtilizationMetricsKeyspaceMissesSum => onUtilizationMetricsKeyspaceMissesSum(),
            _ when this == UtilizationMetricsIsIdleMinimum => onUtilizationMetricsIsIdleMinimum(),
            _ when this == UtilizationMetricsUserConnectedSum => onUtilizationMetricsUserConnectedSum(),
            _ when this == UtilizationMetricsInvocationsSum => onUtilizationMetricsInvocationsSum(),
            _ when this == UtilizationMetricsGetTypeCmdsSum => onUtilizationMetricsGetTypeCmdsSum(),
            _ when this == UtilizationMetricsSetTypeCmdsSum => onUtilizationMetricsSetTypeCmdsSum(),
            _ when this ==
                UtilizationMetricsElastiCacheProcessingUnitsSum => onUtilizationMetricsElastiCacheProcessingUnitsSum(),
            _ when this == UtilizationMetricsCurrConnectionsSum => onUtilizationMetricsCurrConnectionsSum(),
            _ when this == UtilizationMetricsDatabaseConnectionsSum => onUtilizationMetricsDatabaseConnectionsSum(),
            _ when this == Finding => onFinding(),
            _ when this == FindingDescription => onFindingDescription(),
            _ when this == Tags => onTags(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccountId,
        Action onResourceArn,
        Action onResourceId,
        Action onResourceType,
        Action onLastRefreshTimestamp,
        Action onLookbackPeriodInDays,
        Action onSavingsOpportunity,
        Action onSavingsOpportunityAfterDiscount,
        Action onUtilizationMetricsCpuMaximum,
        Action onUtilizationMetricsMemoryMaximum,
        Action onUtilizationMetricsNetworkOutBytesPerSecondMaximum,
        Action onUtilizationMetricsNetworkInBytesPerSecondMaximum,
        Action onUtilizationMetricsDatabaseConnectionsMaximum,
        Action onUtilizationMetricsEbsVolumeReadIopsMaximum,
        Action onUtilizationMetricsEbsVolumeWriteIopsMaximum,
        Action onUtilizationMetricsVolumeReadOpsPerSecondMaximum,
        Action onUtilizationMetricsVolumeWriteOpsPerSecondMaximum,
        Action onUtilizationMetricsActiveConnectionCountMaximum,
        Action onUtilizationMetricsPacketsInFromSourceMaximum,
        Action onUtilizationMetricsPacketsInFromDestinationMaximum,
        Action onUtilizationMetricsConsumedReadCapacityUnitsSum,
        Action onUtilizationMetricsConsumedWriteCapacityUnitsSum,
        Action onUtilizationMetricsNewConnectionsSum,
        Action onUtilizationMetricsEngineCpuUtilizationMaximum,
        Action onUtilizationMetricsCacheHitsSum,
        Action onUtilizationMetricsCacheMissesSum,
        Action onUtilizationMetricsKeyspaceHitsSum,
        Action onUtilizationMetricsKeyspaceMissesSum,
        Action onUtilizationMetricsIsIdleMinimum,
        Action onUtilizationMetricsUserConnectedSum,
        Action onUtilizationMetricsInvocationsSum,
        Action onUtilizationMetricsGetTypeCmdsSum,
        Action onUtilizationMetricsSetTypeCmdsSum,
        Action onUtilizationMetricsElastiCacheProcessingUnitsSum,
        Action onUtilizationMetricsCurrConnectionsSum,
        Action onUtilizationMetricsDatabaseConnectionsSum,
        Action onFinding,
        Action onFindingDescription,
        Action onTags,
        Action<string> otherwise)
    {
        if (this == AccountId) onAccountId();
        else if (this == ResourceArn) onResourceArn();
        else if (this == ResourceId) onResourceId();
        else if (this == ResourceType) onResourceType();
        else if (this == LastRefreshTimestamp) onLastRefreshTimestamp();
        else if (this == LookbackPeriodInDays) onLookbackPeriodInDays();
        else if (this == SavingsOpportunity) onSavingsOpportunity();
        else if (this == SavingsOpportunityAfterDiscount) onSavingsOpportunityAfterDiscount();
        else if (this == UtilizationMetricsCpuMaximum) onUtilizationMetricsCpuMaximum();
        else if (this == UtilizationMetricsMemoryMaximum) onUtilizationMetricsMemoryMaximum();
        else if (this ==
            UtilizationMetricsNetworkOutBytesPerSecondMaximum) onUtilizationMetricsNetworkOutBytesPerSecondMaximum();
        else if (this ==
            UtilizationMetricsNetworkInBytesPerSecondMaximum) onUtilizationMetricsNetworkInBytesPerSecondMaximum();
        else if (this == UtilizationMetricsDatabaseConnectionsMaximum) onUtilizationMetricsDatabaseConnectionsMaximum();
        else if (this == UtilizationMetricsEbsVolumeReadIopsMaximum) onUtilizationMetricsEbsVolumeReadIopsMaximum();
        else if (this == UtilizationMetricsEbsVolumeWriteIopsMaximum) onUtilizationMetricsEbsVolumeWriteIopsMaximum();
        else if (this ==
            UtilizationMetricsVolumeReadOpsPerSecondMaximum) onUtilizationMetricsVolumeReadOpsPerSecondMaximum();
        else if (this ==
            UtilizationMetricsVolumeWriteOpsPerSecondMaximum) onUtilizationMetricsVolumeWriteOpsPerSecondMaximum();
        else if (this ==
            UtilizationMetricsActiveConnectionCountMaximum) onUtilizationMetricsActiveConnectionCountMaximum();
        else if (this == UtilizationMetricsPacketsInFromSourceMaximum) onUtilizationMetricsPacketsInFromSourceMaximum();
        else if (this ==
            UtilizationMetricsPacketsInFromDestinationMaximum) onUtilizationMetricsPacketsInFromDestinationMaximum();
        else if (this ==
            UtilizationMetricsConsumedReadCapacityUnitsSum) onUtilizationMetricsConsumedReadCapacityUnitsSum();
        else if (this ==
            UtilizationMetricsConsumedWriteCapacityUnitsSum) onUtilizationMetricsConsumedWriteCapacityUnitsSum();
        else if (this == UtilizationMetricsNewConnectionsSum) onUtilizationMetricsNewConnectionsSum();
        else if (this ==
            UtilizationMetricsEngineCpuUtilizationMaximum) onUtilizationMetricsEngineCpuUtilizationMaximum();
        else if (this == UtilizationMetricsCacheHitsSum) onUtilizationMetricsCacheHitsSum();
        else if (this == UtilizationMetricsCacheMissesSum) onUtilizationMetricsCacheMissesSum();
        else if (this == UtilizationMetricsKeyspaceHitsSum) onUtilizationMetricsKeyspaceHitsSum();
        else if (this == UtilizationMetricsKeyspaceMissesSum) onUtilizationMetricsKeyspaceMissesSum();
        else if (this == UtilizationMetricsIsIdleMinimum) onUtilizationMetricsIsIdleMinimum();
        else if (this == UtilizationMetricsUserConnectedSum) onUtilizationMetricsUserConnectedSum();
        else if (this == UtilizationMetricsInvocationsSum) onUtilizationMetricsInvocationsSum();
        else if (this == UtilizationMetricsGetTypeCmdsSum) onUtilizationMetricsGetTypeCmdsSum();
        else if (this == UtilizationMetricsSetTypeCmdsSum) onUtilizationMetricsSetTypeCmdsSum();
        else if (this ==
            UtilizationMetricsElastiCacheProcessingUnitsSum) onUtilizationMetricsElastiCacheProcessingUnitsSum();
        else if (this == UtilizationMetricsCurrConnectionsSum) onUtilizationMetricsCurrConnectionsSum();
        else if (this == UtilizationMetricsDatabaseConnectionsSum) onUtilizationMetricsDatabaseConnectionsSum();
        else if (this == Finding) onFinding();
        else if (this == FindingDescription) onFindingDescription();
        else if (this == Tags) onTags();
        else otherwise(Value);
    }
}
