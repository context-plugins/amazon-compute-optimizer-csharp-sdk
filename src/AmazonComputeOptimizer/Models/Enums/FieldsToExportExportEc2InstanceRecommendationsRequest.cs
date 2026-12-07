using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FieldsToExportExportEc2InstanceRecommendationsRequest>))]
public sealed class FieldsToExportExportEc2InstanceRecommendationsRequest : OpenStringEnum<FieldsToExportExportEc2InstanceRecommendationsRequest>
{
    private FieldsToExportExportEc2InstanceRecommendationsRequest(string value) : base(value)
    {
    }

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest AccountId = new("AccountId");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest InstanceArn = new("InstanceArn");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest InstanceName = new("InstanceName");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest Finding = new("Finding");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest FindingReasonCodes = new(
        "FindingReasonCodes");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest LookbackPeriodInDays = new(
        "LookbackPeriodInDays");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest CurrentInstanceType = new(
        "CurrentInstanceType");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest UtilizationMetricsCpuMaximum = new(
        "UtilizationMetricsCpuMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest UtilizationMetricsMemoryMaximum = new(
        "UtilizationMetricsMemoryMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest UtilizationMetricsEbsReadOpsPerSecondMaximum = new(
        "UtilizationMetricsEbsReadOpsPerSecondMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest UtilizationMetricsEbsWriteOpsPerSecondMaximum = new(
        "UtilizationMetricsEbsWriteOpsPerSecondMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest UtilizationMetricsEbsReadBytesPerSecondMaximum = new(
        "UtilizationMetricsEbsReadBytesPerSecondMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest UtilizationMetricsEbsWriteBytesPerSecondMaximum = new(
        "UtilizationMetricsEbsWriteBytesPerSecondMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest UtilizationMetricsDiskReadOpsPerSecondMaximum = new(
        "UtilizationMetricsDiskReadOpsPerSecondMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest UtilizationMetricsDiskWriteOpsPerSecondMaximum = new(
        "UtilizationMetricsDiskWriteOpsPerSecondMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest UtilizationMetricsDiskReadBytesPerSecondMaximum = new(
        "UtilizationMetricsDiskReadBytesPerSecondMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest UtilizationMetricsDiskWriteBytesPerSecondMaximum = new(
        "UtilizationMetricsDiskWriteBytesPerSecondMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest UtilizationMetricsNetworkInBytesPerSecondMaximum = new(
        "UtilizationMetricsNetworkInBytesPerSecondMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest UtilizationMetricsNetworkOutBytesPerSecondMaximum = new(
        "UtilizationMetricsNetworkOutBytesPerSecondMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest UtilizationMetricsNetworkPacketsInPerSecondMaximum = new(
        "UtilizationMetricsNetworkPacketsInPerSecondMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest UtilizationMetricsNetworkPacketsOutPerSecondMaximum = new(
        "UtilizationMetricsNetworkPacketsOutPerSecondMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest CurrentOnDemandPrice = new(
        "CurrentOnDemandPrice");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest CurrentStandardOneYearNoUpfrontReservedPrice = new(
        "CurrentStandardOneYearNoUpfrontReservedPrice");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest CurrentStandardThreeYearNoUpfrontReservedPrice = new(
        "CurrentStandardThreeYearNoUpfrontReservedPrice");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest CurrentVCpus = new("CurrentVCpus");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest CurrentMemory = new("CurrentMemory");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest CurrentStorage = new("CurrentStorage");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest CurrentNetwork = new("CurrentNetwork");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsInstanceType = new(
        "RecommendationOptionsInstanceType");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsProjectedUtilizationMetricsCpuMaximum = new(
        "RecommendationOptionsProjectedUtilizationMetricsCpuMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsProjectedUtilizationMetricsMemoryMaximum = new(
        "RecommendationOptionsProjectedUtilizationMetricsMemoryMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsPlatformDifferences = new(
        "RecommendationOptionsPlatformDifferences");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsPerformanceRisk = new(
        "RecommendationOptionsPerformanceRisk");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsVcpus = new(
        "RecommendationOptionsVcpus");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsMemory = new(
        "RecommendationOptionsMemory");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsStorage = new(
        "RecommendationOptionsStorage");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsNetwork = new(
        "RecommendationOptionsNetwork");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsOnDemandPrice = new(
        "RecommendationOptionsOnDemandPrice");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsStandardOneYearNoUpfrontReservedPrice = new(
        "RecommendationOptionsStandardOneYearNoUpfrontReservedPrice");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsStandardThreeYearNoUpfrontReservedPrice = new(
        "RecommendationOptionsStandardThreeYearNoUpfrontReservedPrice");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationsSourcesRecommendationSourceArn = new(
        "RecommendationsSourcesRecommendationSourceArn");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationsSourcesRecommendationSourceType = new(
        "RecommendationsSourcesRecommendationSourceType");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest LastRefreshTimestamp = new(
        "LastRefreshTimestamp");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest CurrentPerformanceRisk = new(
        "CurrentPerformanceRisk");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsSavingsOpportunityPercentage = new(
        "RecommendationOptionsSavingsOpportunityPercentage");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsEstimatedMonthlySavingsCurrency = new(
        "RecommendationOptionsEstimatedMonthlySavingsCurrency");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsEstimatedMonthlySavingsValue = new(
        "RecommendationOptionsEstimatedMonthlySavingsValue");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest EffectiveRecommendationPreferencesCpuVendorArchitectures = new(
        "EffectiveRecommendationPreferencesCpuVendorArchitectures");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest EffectiveRecommendationPreferencesEnhancedInfrastructureMetrics = new(
        "EffectiveRecommendationPreferencesEnhancedInfrastructureMetrics");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest EffectiveRecommendationPreferencesInferredWorkloadTypes = new(
        "EffectiveRecommendationPreferencesInferredWorkloadTypes");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest InferredWorkloadTypes = new(
        "InferredWorkloadTypes");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsMigrationEffort = new(
        "RecommendationOptionsMigrationEffort");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest EffectiveRecommendationPreferencesExternalMetricsSource = new(
        "EffectiveRecommendationPreferencesExternalMetricsSource");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest Tags = new("Tags");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest InstanceState = new("InstanceState");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest ExternalMetricStatusCode = new(
        "ExternalMetricStatusCode");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest ExternalMetricStatusReason = new(
        "ExternalMetricStatusReason");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest CurrentInstanceGpuInfo = new(
        "CurrentInstanceGpuInfo");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsInstanceGpuInfo = new(
        "RecommendationOptionsInstanceGpuInfo");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest UtilizationMetricsGpuPercentageMaximum = new(
        "UtilizationMetricsGpuPercentageMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest UtilizationMetricsGpuMemoryPercentageMaximum = new(
        "UtilizationMetricsGpuMemoryPercentageMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsProjectedUtilizationMetricsGpuPercentageMaximum = new(
        "RecommendationOptionsProjectedUtilizationMetricsGpuPercentageMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsProjectedUtilizationMetricsGpuMemoryPercentageMaximum = new(
        "RecommendationOptionsProjectedUtilizationMetricsGpuMemoryPercentageMaximum");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest Idle = new("Idle");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest EffectiveRecommendationPreferencesPreferredResources = new(
        "EffectiveRecommendationPreferencesPreferredResources");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest EffectiveRecommendationPreferencesLookBackPeriod = new(
        "EffectiveRecommendationPreferencesLookBackPeriod");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest EffectiveRecommendationPreferencesUtilizationPreferences = new(
        "EffectiveRecommendationPreferencesUtilizationPreferences");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest EffectiveRecommendationPreferencesSavingsEstimationMode = new(
        "EffectiveRecommendationPreferencesSavingsEstimationMode");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsSavingsOpportunityAfterDiscountsPercentage = new(
        "RecommendationOptionsSavingsOpportunityAfterDiscountsPercentage");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts = new(
        "RecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts");

    public static readonly FieldsToExportExportEc2InstanceRecommendationsRequest RecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts = new(
        "RecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts");

    public TResult Match<TResult>(Func<TResult> onAccountId,
        Func<TResult> onInstanceArn,
        Func<TResult> onInstanceName,
        Func<TResult> onFinding,
        Func<TResult> onFindingReasonCodes,
        Func<TResult> onLookbackPeriodInDays,
        Func<TResult> onCurrentInstanceType,
        Func<TResult> onUtilizationMetricsCpuMaximum,
        Func<TResult> onUtilizationMetricsMemoryMaximum,
        Func<TResult> onUtilizationMetricsEbsReadOpsPerSecondMaximum,
        Func<TResult> onUtilizationMetricsEbsWriteOpsPerSecondMaximum,
        Func<TResult> onUtilizationMetricsEbsReadBytesPerSecondMaximum,
        Func<TResult> onUtilizationMetricsEbsWriteBytesPerSecondMaximum,
        Func<TResult> onUtilizationMetricsDiskReadOpsPerSecondMaximum,
        Func<TResult> onUtilizationMetricsDiskWriteOpsPerSecondMaximum,
        Func<TResult> onUtilizationMetricsDiskReadBytesPerSecondMaximum,
        Func<TResult> onUtilizationMetricsDiskWriteBytesPerSecondMaximum,
        Func<TResult> onUtilizationMetricsNetworkInBytesPerSecondMaximum,
        Func<TResult> onUtilizationMetricsNetworkOutBytesPerSecondMaximum,
        Func<TResult> onUtilizationMetricsNetworkPacketsInPerSecondMaximum,
        Func<TResult> onUtilizationMetricsNetworkPacketsOutPerSecondMaximum,
        Func<TResult> onCurrentOnDemandPrice,
        Func<TResult> onCurrentStandardOneYearNoUpfrontReservedPrice,
        Func<TResult> onCurrentStandardThreeYearNoUpfrontReservedPrice,
        Func<TResult> onCurrentVCpus,
        Func<TResult> onCurrentMemory,
        Func<TResult> onCurrentStorage,
        Func<TResult> onCurrentNetwork,
        Func<TResult> onRecommendationOptionsInstanceType,
        Func<TResult> onRecommendationOptionsProjectedUtilizationMetricsCpuMaximum,
        Func<TResult> onRecommendationOptionsProjectedUtilizationMetricsMemoryMaximum,
        Func<TResult> onRecommendationOptionsPlatformDifferences,
        Func<TResult> onRecommendationOptionsPerformanceRisk,
        Func<TResult> onRecommendationOptionsVcpus,
        Func<TResult> onRecommendationOptionsMemory,
        Func<TResult> onRecommendationOptionsStorage,
        Func<TResult> onRecommendationOptionsNetwork,
        Func<TResult> onRecommendationOptionsOnDemandPrice,
        Func<TResult> onRecommendationOptionsStandardOneYearNoUpfrontReservedPrice,
        Func<TResult> onRecommendationOptionsStandardThreeYearNoUpfrontReservedPrice,
        Func<TResult> onRecommendationsSourcesRecommendationSourceArn,
        Func<TResult> onRecommendationsSourcesRecommendationSourceType,
        Func<TResult> onLastRefreshTimestamp,
        Func<TResult> onCurrentPerformanceRisk,
        Func<TResult> onRecommendationOptionsSavingsOpportunityPercentage,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsCurrency,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsValue,
        Func<TResult> onEffectiveRecommendationPreferencesCpuVendorArchitectures,
        Func<TResult> onEffectiveRecommendationPreferencesEnhancedInfrastructureMetrics,
        Func<TResult> onEffectiveRecommendationPreferencesInferredWorkloadTypes,
        Func<TResult> onInferredWorkloadTypes,
        Func<TResult> onRecommendationOptionsMigrationEffort,
        Func<TResult> onEffectiveRecommendationPreferencesExternalMetricsSource,
        Func<TResult> onTags,
        Func<TResult> onInstanceState,
        Func<TResult> onExternalMetricStatusCode,
        Func<TResult> onExternalMetricStatusReason,
        Func<TResult> onCurrentInstanceGpuInfo,
        Func<TResult> onRecommendationOptionsInstanceGpuInfo,
        Func<TResult> onUtilizationMetricsGpuPercentageMaximum,
        Func<TResult> onUtilizationMetricsGpuMemoryPercentageMaximum,
        Func<TResult> onRecommendationOptionsProjectedUtilizationMetricsGpuPercentageMaximum,
        Func<TResult> onRecommendationOptionsProjectedUtilizationMetricsGpuMemoryPercentageMaximum,
        Func<TResult> onIdle,
        Func<TResult> onEffectiveRecommendationPreferencesPreferredResources,
        Func<TResult> onEffectiveRecommendationPreferencesLookBackPeriod,
        Func<TResult> onEffectiveRecommendationPreferencesUtilizationPreferences,
        Func<TResult> onEffectiveRecommendationPreferencesSavingsEstimationMode,
        Func<TResult> onRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountId => onAccountId(),
            _ when this == InstanceArn => onInstanceArn(),
            _ when this == InstanceName => onInstanceName(),
            _ when this == Finding => onFinding(),
            _ when this == FindingReasonCodes => onFindingReasonCodes(),
            _ when this == LookbackPeriodInDays => onLookbackPeriodInDays(),
            _ when this == CurrentInstanceType => onCurrentInstanceType(),
            _ when this == UtilizationMetricsCpuMaximum => onUtilizationMetricsCpuMaximum(),
            _ when this == UtilizationMetricsMemoryMaximum => onUtilizationMetricsMemoryMaximum(),
            _ when this ==
                UtilizationMetricsEbsReadOpsPerSecondMaximum => onUtilizationMetricsEbsReadOpsPerSecondMaximum(),
            _ when this ==
                UtilizationMetricsEbsWriteOpsPerSecondMaximum => onUtilizationMetricsEbsWriteOpsPerSecondMaximum(),
            _ when this ==
                UtilizationMetricsEbsReadBytesPerSecondMaximum => onUtilizationMetricsEbsReadBytesPerSecondMaximum(),
            _ when this ==
                UtilizationMetricsEbsWriteBytesPerSecondMaximum => onUtilizationMetricsEbsWriteBytesPerSecondMaximum(),
            _ when this ==
                UtilizationMetricsDiskReadOpsPerSecondMaximum => onUtilizationMetricsDiskReadOpsPerSecondMaximum(),
            _ when this ==
                UtilizationMetricsDiskWriteOpsPerSecondMaximum => onUtilizationMetricsDiskWriteOpsPerSecondMaximum(),
            _ when this ==
                UtilizationMetricsDiskReadBytesPerSecondMaximum => onUtilizationMetricsDiskReadBytesPerSecondMaximum(),
            _ when this ==
                UtilizationMetricsDiskWriteBytesPerSecondMaximum => onUtilizationMetricsDiskWriteBytesPerSecondMaximum(),
            _ when this ==
                UtilizationMetricsNetworkInBytesPerSecondMaximum => onUtilizationMetricsNetworkInBytesPerSecondMaximum(),
            _ when this ==
                UtilizationMetricsNetworkOutBytesPerSecondMaximum => onUtilizationMetricsNetworkOutBytesPerSecondMaximum(),
            _ when this ==
                UtilizationMetricsNetworkPacketsInPerSecondMaximum => onUtilizationMetricsNetworkPacketsInPerSecondMaximum(),
            _ when this ==
                UtilizationMetricsNetworkPacketsOutPerSecondMaximum => onUtilizationMetricsNetworkPacketsOutPerSecondMaximum(),
            _ when this == CurrentOnDemandPrice => onCurrentOnDemandPrice(),
            _ when this ==
                CurrentStandardOneYearNoUpfrontReservedPrice => onCurrentStandardOneYearNoUpfrontReservedPrice(),
            _ when this ==
                CurrentStandardThreeYearNoUpfrontReservedPrice => onCurrentStandardThreeYearNoUpfrontReservedPrice(),
            _ when this == CurrentVCpus => onCurrentVCpus(),
            _ when this == CurrentMemory => onCurrentMemory(),
            _ when this == CurrentStorage => onCurrentStorage(),
            _ when this == CurrentNetwork => onCurrentNetwork(),
            _ when this == RecommendationOptionsInstanceType => onRecommendationOptionsInstanceType(),
            _ when this ==
                RecommendationOptionsProjectedUtilizationMetricsCpuMaximum => onRecommendationOptionsProjectedUtilizationMetricsCpuMaximum(),
            _ when this ==
                RecommendationOptionsProjectedUtilizationMetricsMemoryMaximum => onRecommendationOptionsProjectedUtilizationMetricsMemoryMaximum(),
            _ when this == RecommendationOptionsPlatformDifferences => onRecommendationOptionsPlatformDifferences(),
            _ when this == RecommendationOptionsPerformanceRisk => onRecommendationOptionsPerformanceRisk(),
            _ when this == RecommendationOptionsVcpus => onRecommendationOptionsVcpus(),
            _ when this == RecommendationOptionsMemory => onRecommendationOptionsMemory(),
            _ when this == RecommendationOptionsStorage => onRecommendationOptionsStorage(),
            _ when this == RecommendationOptionsNetwork => onRecommendationOptionsNetwork(),
            _ when this == RecommendationOptionsOnDemandPrice => onRecommendationOptionsOnDemandPrice(),
            _ when this ==
                RecommendationOptionsStandardOneYearNoUpfrontReservedPrice => onRecommendationOptionsStandardOneYearNoUpfrontReservedPrice(),
            _ when this ==
                RecommendationOptionsStandardThreeYearNoUpfrontReservedPrice => onRecommendationOptionsStandardThreeYearNoUpfrontReservedPrice(),
            _ when this ==
                RecommendationsSourcesRecommendationSourceArn => onRecommendationsSourcesRecommendationSourceArn(),
            _ when this ==
                RecommendationsSourcesRecommendationSourceType => onRecommendationsSourcesRecommendationSourceType(),
            _ when this == LastRefreshTimestamp => onLastRefreshTimestamp(),
            _ when this == CurrentPerformanceRisk => onCurrentPerformanceRisk(),
            _ when this ==
                RecommendationOptionsSavingsOpportunityPercentage => onRecommendationOptionsSavingsOpportunityPercentage(),
            _ when this ==
                RecommendationOptionsEstimatedMonthlySavingsCurrency => onRecommendationOptionsEstimatedMonthlySavingsCurrency(),
            _ when this ==
                RecommendationOptionsEstimatedMonthlySavingsValue => onRecommendationOptionsEstimatedMonthlySavingsValue(),
            _ when this ==
                EffectiveRecommendationPreferencesCpuVendorArchitectures => onEffectiveRecommendationPreferencesCpuVendorArchitectures(),
            _ when this ==
                EffectiveRecommendationPreferencesEnhancedInfrastructureMetrics => onEffectiveRecommendationPreferencesEnhancedInfrastructureMetrics(),
            _ when this ==
                EffectiveRecommendationPreferencesInferredWorkloadTypes => onEffectiveRecommendationPreferencesInferredWorkloadTypes(),
            _ when this == InferredWorkloadTypes => onInferredWorkloadTypes(),
            _ when this == RecommendationOptionsMigrationEffort => onRecommendationOptionsMigrationEffort(),
            _ when this ==
                EffectiveRecommendationPreferencesExternalMetricsSource => onEffectiveRecommendationPreferencesExternalMetricsSource(),
            _ when this == Tags => onTags(),
            _ when this == InstanceState => onInstanceState(),
            _ when this == ExternalMetricStatusCode => onExternalMetricStatusCode(),
            _ when this == ExternalMetricStatusReason => onExternalMetricStatusReason(),
            _ when this == CurrentInstanceGpuInfo => onCurrentInstanceGpuInfo(),
            _ when this == RecommendationOptionsInstanceGpuInfo => onRecommendationOptionsInstanceGpuInfo(),
            _ when this == UtilizationMetricsGpuPercentageMaximum => onUtilizationMetricsGpuPercentageMaximum(),
            _ when this ==
                UtilizationMetricsGpuMemoryPercentageMaximum => onUtilizationMetricsGpuMemoryPercentageMaximum(),
            _ when this ==
                RecommendationOptionsProjectedUtilizationMetricsGpuPercentageMaximum => onRecommendationOptionsProjectedUtilizationMetricsGpuPercentageMaximum(),
            _ when this ==
                RecommendationOptionsProjectedUtilizationMetricsGpuMemoryPercentageMaximum => onRecommendationOptionsProjectedUtilizationMetricsGpuMemoryPercentageMaximum(),
            _ when this == Idle => onIdle(),
            _ when this ==
                EffectiveRecommendationPreferencesPreferredResources => onEffectiveRecommendationPreferencesPreferredResources(),
            _ when this ==
                EffectiveRecommendationPreferencesLookBackPeriod => onEffectiveRecommendationPreferencesLookBackPeriod(),
            _ when this ==
                EffectiveRecommendationPreferencesUtilizationPreferences => onEffectiveRecommendationPreferencesUtilizationPreferences(),
            _ when this ==
                EffectiveRecommendationPreferencesSavingsEstimationMode => onEffectiveRecommendationPreferencesSavingsEstimationMode(),
            _ when this ==
                RecommendationOptionsSavingsOpportunityAfterDiscountsPercentage => onRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage(),
            _ when this ==
                RecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts => onRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts(),
            _ when this ==
                RecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts => onRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccountId,
        Action onInstanceArn,
        Action onInstanceName,
        Action onFinding,
        Action onFindingReasonCodes,
        Action onLookbackPeriodInDays,
        Action onCurrentInstanceType,
        Action onUtilizationMetricsCpuMaximum,
        Action onUtilizationMetricsMemoryMaximum,
        Action onUtilizationMetricsEbsReadOpsPerSecondMaximum,
        Action onUtilizationMetricsEbsWriteOpsPerSecondMaximum,
        Action onUtilizationMetricsEbsReadBytesPerSecondMaximum,
        Action onUtilizationMetricsEbsWriteBytesPerSecondMaximum,
        Action onUtilizationMetricsDiskReadOpsPerSecondMaximum,
        Action onUtilizationMetricsDiskWriteOpsPerSecondMaximum,
        Action onUtilizationMetricsDiskReadBytesPerSecondMaximum,
        Action onUtilizationMetricsDiskWriteBytesPerSecondMaximum,
        Action onUtilizationMetricsNetworkInBytesPerSecondMaximum,
        Action onUtilizationMetricsNetworkOutBytesPerSecondMaximum,
        Action onUtilizationMetricsNetworkPacketsInPerSecondMaximum,
        Action onUtilizationMetricsNetworkPacketsOutPerSecondMaximum,
        Action onCurrentOnDemandPrice,
        Action onCurrentStandardOneYearNoUpfrontReservedPrice,
        Action onCurrentStandardThreeYearNoUpfrontReservedPrice,
        Action onCurrentVCpus,
        Action onCurrentMemory,
        Action onCurrentStorage,
        Action onCurrentNetwork,
        Action onRecommendationOptionsInstanceType,
        Action onRecommendationOptionsProjectedUtilizationMetricsCpuMaximum,
        Action onRecommendationOptionsProjectedUtilizationMetricsMemoryMaximum,
        Action onRecommendationOptionsPlatformDifferences,
        Action onRecommendationOptionsPerformanceRisk,
        Action onRecommendationOptionsVcpus,
        Action onRecommendationOptionsMemory,
        Action onRecommendationOptionsStorage,
        Action onRecommendationOptionsNetwork,
        Action onRecommendationOptionsOnDemandPrice,
        Action onRecommendationOptionsStandardOneYearNoUpfrontReservedPrice,
        Action onRecommendationOptionsStandardThreeYearNoUpfrontReservedPrice,
        Action onRecommendationsSourcesRecommendationSourceArn,
        Action onRecommendationsSourcesRecommendationSourceType,
        Action onLastRefreshTimestamp,
        Action onCurrentPerformanceRisk,
        Action onRecommendationOptionsSavingsOpportunityPercentage,
        Action onRecommendationOptionsEstimatedMonthlySavingsCurrency,
        Action onRecommendationOptionsEstimatedMonthlySavingsValue,
        Action onEffectiveRecommendationPreferencesCpuVendorArchitectures,
        Action onEffectiveRecommendationPreferencesEnhancedInfrastructureMetrics,
        Action onEffectiveRecommendationPreferencesInferredWorkloadTypes,
        Action onInferredWorkloadTypes,
        Action onRecommendationOptionsMigrationEffort,
        Action onEffectiveRecommendationPreferencesExternalMetricsSource,
        Action onTags,
        Action onInstanceState,
        Action onExternalMetricStatusCode,
        Action onExternalMetricStatusReason,
        Action onCurrentInstanceGpuInfo,
        Action onRecommendationOptionsInstanceGpuInfo,
        Action onUtilizationMetricsGpuPercentageMaximum,
        Action onUtilizationMetricsGpuMemoryPercentageMaximum,
        Action onRecommendationOptionsProjectedUtilizationMetricsGpuPercentageMaximum,
        Action onRecommendationOptionsProjectedUtilizationMetricsGpuMemoryPercentageMaximum,
        Action onIdle,
        Action onEffectiveRecommendationPreferencesPreferredResources,
        Action onEffectiveRecommendationPreferencesLookBackPeriod,
        Action onEffectiveRecommendationPreferencesUtilizationPreferences,
        Action onEffectiveRecommendationPreferencesSavingsEstimationMode,
        Action onRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage,
        Action onRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts,
        Action onRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts,
        Action<string> otherwise)
    {
        if (this == AccountId) onAccountId();
        else if (this == InstanceArn) onInstanceArn();
        else if (this == InstanceName) onInstanceName();
        else if (this == Finding) onFinding();
        else if (this == FindingReasonCodes) onFindingReasonCodes();
        else if (this == LookbackPeriodInDays) onLookbackPeriodInDays();
        else if (this == CurrentInstanceType) onCurrentInstanceType();
        else if (this == UtilizationMetricsCpuMaximum) onUtilizationMetricsCpuMaximum();
        else if (this == UtilizationMetricsMemoryMaximum) onUtilizationMetricsMemoryMaximum();
        else if (this == UtilizationMetricsEbsReadOpsPerSecondMaximum) onUtilizationMetricsEbsReadOpsPerSecondMaximum();
        else if (this ==
            UtilizationMetricsEbsWriteOpsPerSecondMaximum) onUtilizationMetricsEbsWriteOpsPerSecondMaximum();
        else if (this ==
            UtilizationMetricsEbsReadBytesPerSecondMaximum) onUtilizationMetricsEbsReadBytesPerSecondMaximum();
        else if (this ==
            UtilizationMetricsEbsWriteBytesPerSecondMaximum) onUtilizationMetricsEbsWriteBytesPerSecondMaximum();
        else if (this ==
            UtilizationMetricsDiskReadOpsPerSecondMaximum) onUtilizationMetricsDiskReadOpsPerSecondMaximum();
        else if (this ==
            UtilizationMetricsDiskWriteOpsPerSecondMaximum) onUtilizationMetricsDiskWriteOpsPerSecondMaximum();
        else if (this ==
            UtilizationMetricsDiskReadBytesPerSecondMaximum) onUtilizationMetricsDiskReadBytesPerSecondMaximum();
        else if (this ==
            UtilizationMetricsDiskWriteBytesPerSecondMaximum) onUtilizationMetricsDiskWriteBytesPerSecondMaximum();
        else if (this ==
            UtilizationMetricsNetworkInBytesPerSecondMaximum) onUtilizationMetricsNetworkInBytesPerSecondMaximum();
        else if (this ==
            UtilizationMetricsNetworkOutBytesPerSecondMaximum) onUtilizationMetricsNetworkOutBytesPerSecondMaximum();
        else if (this ==
            UtilizationMetricsNetworkPacketsInPerSecondMaximum) onUtilizationMetricsNetworkPacketsInPerSecondMaximum();
        else if (this ==
            UtilizationMetricsNetworkPacketsOutPerSecondMaximum) onUtilizationMetricsNetworkPacketsOutPerSecondMaximum();
        else if (this == CurrentOnDemandPrice) onCurrentOnDemandPrice();
        else if (this == CurrentStandardOneYearNoUpfrontReservedPrice) onCurrentStandardOneYearNoUpfrontReservedPrice();
        else if (this ==
            CurrentStandardThreeYearNoUpfrontReservedPrice) onCurrentStandardThreeYearNoUpfrontReservedPrice();
        else if (this == CurrentVCpus) onCurrentVCpus();
        else if (this == CurrentMemory) onCurrentMemory();
        else if (this == CurrentStorage) onCurrentStorage();
        else if (this == CurrentNetwork) onCurrentNetwork();
        else if (this == RecommendationOptionsInstanceType) onRecommendationOptionsInstanceType();
        else if (this ==
            RecommendationOptionsProjectedUtilizationMetricsCpuMaximum) onRecommendationOptionsProjectedUtilizationMetricsCpuMaximum();
        else if (this ==
            RecommendationOptionsProjectedUtilizationMetricsMemoryMaximum) onRecommendationOptionsProjectedUtilizationMetricsMemoryMaximum();
        else if (this == RecommendationOptionsPlatformDifferences) onRecommendationOptionsPlatformDifferences();
        else if (this == RecommendationOptionsPerformanceRisk) onRecommendationOptionsPerformanceRisk();
        else if (this == RecommendationOptionsVcpus) onRecommendationOptionsVcpus();
        else if (this == RecommendationOptionsMemory) onRecommendationOptionsMemory();
        else if (this == RecommendationOptionsStorage) onRecommendationOptionsStorage();
        else if (this == RecommendationOptionsNetwork) onRecommendationOptionsNetwork();
        else if (this == RecommendationOptionsOnDemandPrice) onRecommendationOptionsOnDemandPrice();
        else if (this ==
            RecommendationOptionsStandardOneYearNoUpfrontReservedPrice) onRecommendationOptionsStandardOneYearNoUpfrontReservedPrice();
        else if (this ==
            RecommendationOptionsStandardThreeYearNoUpfrontReservedPrice) onRecommendationOptionsStandardThreeYearNoUpfrontReservedPrice();
        else if (this ==
            RecommendationsSourcesRecommendationSourceArn) onRecommendationsSourcesRecommendationSourceArn();
        else if (this ==
            RecommendationsSourcesRecommendationSourceType) onRecommendationsSourcesRecommendationSourceType();
        else if (this == LastRefreshTimestamp) onLastRefreshTimestamp();
        else if (this == CurrentPerformanceRisk) onCurrentPerformanceRisk();
        else if (this ==
            RecommendationOptionsSavingsOpportunityPercentage) onRecommendationOptionsSavingsOpportunityPercentage();
        else if (this ==
            RecommendationOptionsEstimatedMonthlySavingsCurrency) onRecommendationOptionsEstimatedMonthlySavingsCurrency();
        else if (this ==
            RecommendationOptionsEstimatedMonthlySavingsValue) onRecommendationOptionsEstimatedMonthlySavingsValue();
        else if (this ==
            EffectiveRecommendationPreferencesCpuVendorArchitectures) onEffectiveRecommendationPreferencesCpuVendorArchitectures();
        else if (this ==
            EffectiveRecommendationPreferencesEnhancedInfrastructureMetrics) onEffectiveRecommendationPreferencesEnhancedInfrastructureMetrics();
        else if (this ==
            EffectiveRecommendationPreferencesInferredWorkloadTypes) onEffectiveRecommendationPreferencesInferredWorkloadTypes();
        else if (this == InferredWorkloadTypes) onInferredWorkloadTypes();
        else if (this == RecommendationOptionsMigrationEffort) onRecommendationOptionsMigrationEffort();
        else if (this ==
            EffectiveRecommendationPreferencesExternalMetricsSource) onEffectiveRecommendationPreferencesExternalMetricsSource();
        else if (this == Tags) onTags();
        else if (this == InstanceState) onInstanceState();
        else if (this == ExternalMetricStatusCode) onExternalMetricStatusCode();
        else if (this == ExternalMetricStatusReason) onExternalMetricStatusReason();
        else if (this == CurrentInstanceGpuInfo) onCurrentInstanceGpuInfo();
        else if (this == RecommendationOptionsInstanceGpuInfo) onRecommendationOptionsInstanceGpuInfo();
        else if (this == UtilizationMetricsGpuPercentageMaximum) onUtilizationMetricsGpuPercentageMaximum();
        else if (this == UtilizationMetricsGpuMemoryPercentageMaximum) onUtilizationMetricsGpuMemoryPercentageMaximum();
        else if (this ==
            RecommendationOptionsProjectedUtilizationMetricsGpuPercentageMaximum) onRecommendationOptionsProjectedUtilizationMetricsGpuPercentageMaximum();
        else if (this ==
            RecommendationOptionsProjectedUtilizationMetricsGpuMemoryPercentageMaximum) onRecommendationOptionsProjectedUtilizationMetricsGpuMemoryPercentageMaximum();
        else if (this == Idle) onIdle();
        else if (this ==
            EffectiveRecommendationPreferencesPreferredResources) onEffectiveRecommendationPreferencesPreferredResources();
        else if (this ==
            EffectiveRecommendationPreferencesLookBackPeriod) onEffectiveRecommendationPreferencesLookBackPeriod();
        else if (this ==
            EffectiveRecommendationPreferencesUtilizationPreferences) onEffectiveRecommendationPreferencesUtilizationPreferences();
        else if (this ==
            EffectiveRecommendationPreferencesSavingsEstimationMode) onEffectiveRecommendationPreferencesSavingsEstimationMode();
        else if (this ==
            RecommendationOptionsSavingsOpportunityAfterDiscountsPercentage) onRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage();
        else if (this ==
            RecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts) onRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts();
        else if (this ==
            RecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts) onRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts();
        else otherwise(Value);
    }
}
