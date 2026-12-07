using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FieldsToExport>))]
public sealed class FieldsToExport : OpenStringEnum<FieldsToExport>
{
    private FieldsToExport(string value) : base(value)
    {
    }

    public static readonly FieldsToExport AccountId = new("AccountId");

    public static readonly FieldsToExport AutoScalingGroupArn = new("AutoScalingGroupArn");

    public static readonly FieldsToExport AutoScalingGroupName = new("AutoScalingGroupName");

    public static readonly FieldsToExport Finding = new("Finding");

    public static readonly FieldsToExport UtilizationMetricsCpuMaximum = new("UtilizationMetricsCpuMaximum");

    public static readonly FieldsToExport UtilizationMetricsMemoryMaximum = new("UtilizationMetricsMemoryMaximum");

    public static readonly FieldsToExport UtilizationMetricsEbsReadOpsPerSecondMaximum = new(
        "UtilizationMetricsEbsReadOpsPerSecondMaximum");

    public static readonly FieldsToExport UtilizationMetricsEbsWriteOpsPerSecondMaximum = new(
        "UtilizationMetricsEbsWriteOpsPerSecondMaximum");

    public static readonly FieldsToExport UtilizationMetricsEbsReadBytesPerSecondMaximum = new(
        "UtilizationMetricsEbsReadBytesPerSecondMaximum");

    public static readonly FieldsToExport UtilizationMetricsEbsWriteBytesPerSecondMaximum = new(
        "UtilizationMetricsEbsWriteBytesPerSecondMaximum");

    public static readonly FieldsToExport UtilizationMetricsDiskReadOpsPerSecondMaximum = new(
        "UtilizationMetricsDiskReadOpsPerSecondMaximum");

    public static readonly FieldsToExport UtilizationMetricsDiskWriteOpsPerSecondMaximum = new(
        "UtilizationMetricsDiskWriteOpsPerSecondMaximum");

    public static readonly FieldsToExport UtilizationMetricsDiskReadBytesPerSecondMaximum = new(
        "UtilizationMetricsDiskReadBytesPerSecondMaximum");

    public static readonly FieldsToExport UtilizationMetricsDiskWriteBytesPerSecondMaximum = new(
        "UtilizationMetricsDiskWriteBytesPerSecondMaximum");

    public static readonly FieldsToExport UtilizationMetricsNetworkInBytesPerSecondMaximum = new(
        "UtilizationMetricsNetworkInBytesPerSecondMaximum");

    public static readonly FieldsToExport UtilizationMetricsNetworkOutBytesPerSecondMaximum = new(
        "UtilizationMetricsNetworkOutBytesPerSecondMaximum");

    public static readonly FieldsToExport UtilizationMetricsNetworkPacketsInPerSecondMaximum = new(
        "UtilizationMetricsNetworkPacketsInPerSecondMaximum");

    public static readonly FieldsToExport UtilizationMetricsNetworkPacketsOutPerSecondMaximum = new(
        "UtilizationMetricsNetworkPacketsOutPerSecondMaximum");

    public static readonly FieldsToExport LookbackPeriodInDays = new("LookbackPeriodInDays");

    public static readonly FieldsToExport CurrentConfigurationInstanceType = new("CurrentConfigurationInstanceType");

    public static readonly FieldsToExport CurrentConfigurationDesiredCapacity = new(
        "CurrentConfigurationDesiredCapacity");

    public static readonly FieldsToExport CurrentConfigurationMinSize = new("CurrentConfigurationMinSize");

    public static readonly FieldsToExport CurrentConfigurationMaxSize = new("CurrentConfigurationMaxSize");

    public static readonly FieldsToExport CurrentConfigurationAllocationStrategy = new(
        "CurrentConfigurationAllocationStrategy");

    public static readonly FieldsToExport CurrentConfigurationMixedInstanceTypes = new(
        "CurrentConfigurationMixedInstanceTypes");

    public static readonly FieldsToExport CurrentConfigurationType = new("CurrentConfigurationType");

    public static readonly FieldsToExport CurrentOnDemandPrice = new("CurrentOnDemandPrice");

    public static readonly FieldsToExport CurrentStandardOneYearNoUpfrontReservedPrice = new(
        "CurrentStandardOneYearNoUpfrontReservedPrice");

    public static readonly FieldsToExport CurrentStandardThreeYearNoUpfrontReservedPrice = new(
        "CurrentStandardThreeYearNoUpfrontReservedPrice");

    public static readonly FieldsToExport CurrentVCpus = new("CurrentVCpus");

    public static readonly FieldsToExport CurrentMemory = new("CurrentMemory");

    public static readonly FieldsToExport CurrentStorage = new("CurrentStorage");

    public static readonly FieldsToExport CurrentNetwork = new("CurrentNetwork");

    public static readonly FieldsToExport RecommendationOptionsConfigurationInstanceType = new(
        "RecommendationOptionsConfigurationInstanceType");

    public static readonly FieldsToExport RecommendationOptionsConfigurationDesiredCapacity = new(
        "RecommendationOptionsConfigurationDesiredCapacity");

    public static readonly FieldsToExport RecommendationOptionsConfigurationMinSize = new(
        "RecommendationOptionsConfigurationMinSize");

    public static readonly FieldsToExport RecommendationOptionsConfigurationMaxSize = new(
        "RecommendationOptionsConfigurationMaxSize");

    public static readonly FieldsToExport RecommendationOptionsConfigurationEstimatedInstanceHourReductionPercentage = new(
        "RecommendationOptionsConfigurationEstimatedInstanceHourReductionPercentage");

    public static readonly FieldsToExport RecommendationOptionsConfigurationAllocationStrategy = new(
        "RecommendationOptionsConfigurationAllocationStrategy");

    public static readonly FieldsToExport RecommendationOptionsConfigurationMixedInstanceTypes = new(
        "RecommendationOptionsConfigurationMixedInstanceTypes");

    public static readonly FieldsToExport RecommendationOptionsConfigurationType = new(
        "RecommendationOptionsConfigurationType");

    public static readonly FieldsToExport RecommendationOptionsProjectedUtilizationMetricsCpuMaximum = new(
        "RecommendationOptionsProjectedUtilizationMetricsCpuMaximum");

    public static readonly FieldsToExport RecommendationOptionsProjectedUtilizationMetricsMemoryMaximum = new(
        "RecommendationOptionsProjectedUtilizationMetricsMemoryMaximum");

    public static readonly FieldsToExport RecommendationOptionsPerformanceRisk = new(
        "RecommendationOptionsPerformanceRisk");

    public static readonly FieldsToExport RecommendationOptionsOnDemandPrice = new(
        "RecommendationOptionsOnDemandPrice");

    public static readonly FieldsToExport RecommendationOptionsStandardOneYearNoUpfrontReservedPrice = new(
        "RecommendationOptionsStandardOneYearNoUpfrontReservedPrice");

    public static readonly FieldsToExport RecommendationOptionsStandardThreeYearNoUpfrontReservedPrice = new(
        "RecommendationOptionsStandardThreeYearNoUpfrontReservedPrice");

    public static readonly FieldsToExport RecommendationOptionsVcpus = new("RecommendationOptionsVcpus");

    public static readonly FieldsToExport RecommendationOptionsMemory = new("RecommendationOptionsMemory");

    public static readonly FieldsToExport RecommendationOptionsStorage = new("RecommendationOptionsStorage");

    public static readonly FieldsToExport RecommendationOptionsNetwork = new("RecommendationOptionsNetwork");

    public static readonly FieldsToExport LastRefreshTimestamp = new("LastRefreshTimestamp");

    public static readonly FieldsToExport CurrentPerformanceRisk = new("CurrentPerformanceRisk");

    public static readonly FieldsToExport RecommendationOptionsSavingsOpportunityPercentage = new(
        "RecommendationOptionsSavingsOpportunityPercentage");

    public static readonly FieldsToExport RecommendationOptionsEstimatedMonthlySavingsCurrency = new(
        "RecommendationOptionsEstimatedMonthlySavingsCurrency");

    public static readonly FieldsToExport RecommendationOptionsEstimatedMonthlySavingsValue = new(
        "RecommendationOptionsEstimatedMonthlySavingsValue");

    public static readonly FieldsToExport EffectiveRecommendationPreferencesCpuVendorArchitectures = new(
        "EffectiveRecommendationPreferencesCpuVendorArchitectures");

    public static readonly FieldsToExport EffectiveRecommendationPreferencesEnhancedInfrastructureMetrics = new(
        "EffectiveRecommendationPreferencesEnhancedInfrastructureMetrics");

    public static readonly FieldsToExport EffectiveRecommendationPreferencesInferredWorkloadTypes = new(
        "EffectiveRecommendationPreferencesInferredWorkloadTypes");

    public static readonly FieldsToExport EffectiveRecommendationPreferencesPreferredResources = new(
        "EffectiveRecommendationPreferencesPreferredResources");

    public static readonly FieldsToExport EffectiveRecommendationPreferencesLookBackPeriod = new(
        "EffectiveRecommendationPreferencesLookBackPeriod");

    public static readonly FieldsToExport InferredWorkloadTypes = new("InferredWorkloadTypes");

    public static readonly FieldsToExport RecommendationOptionsMigrationEffort = new(
        "RecommendationOptionsMigrationEffort");

    public static readonly FieldsToExport CurrentInstanceGpuInfo = new("CurrentInstanceGpuInfo");

    public static readonly FieldsToExport RecommendationOptionsInstanceGpuInfo = new(
        "RecommendationOptionsInstanceGpuInfo");

    public static readonly FieldsToExport UtilizationMetricsGpuPercentageMaximum = new(
        "UtilizationMetricsGpuPercentageMaximum");

    public static readonly FieldsToExport UtilizationMetricsGpuMemoryPercentageMaximum = new(
        "UtilizationMetricsGpuMemoryPercentageMaximum");

    public static readonly FieldsToExport RecommendationOptionsProjectedUtilizationMetricsGpuPercentageMaximum = new(
        "RecommendationOptionsProjectedUtilizationMetricsGpuPercentageMaximum");

    public static readonly FieldsToExport RecommendationOptionsProjectedUtilizationMetricsGpuMemoryPercentageMaximum = new(
        "RecommendationOptionsProjectedUtilizationMetricsGpuMemoryPercentageMaximum");

    public static readonly FieldsToExport EffectiveRecommendationPreferencesSavingsEstimationMode = new(
        "EffectiveRecommendationPreferencesSavingsEstimationMode");

    public static readonly FieldsToExport RecommendationOptionsSavingsOpportunityAfterDiscountsPercentage = new(
        "RecommendationOptionsSavingsOpportunityAfterDiscountsPercentage");

    public static readonly FieldsToExport RecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts = new(
        "RecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts");

    public static readonly FieldsToExport RecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts = new(
        "RecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts");

    public TResult Match<TResult>(Func<TResult> onAccountId,
        Func<TResult> onAutoScalingGroupArn,
        Func<TResult> onAutoScalingGroupName,
        Func<TResult> onFinding,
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
        Func<TResult> onLookbackPeriodInDays,
        Func<TResult> onCurrentConfigurationInstanceType,
        Func<TResult> onCurrentConfigurationDesiredCapacity,
        Func<TResult> onCurrentConfigurationMinSize,
        Func<TResult> onCurrentConfigurationMaxSize,
        Func<TResult> onCurrentConfigurationAllocationStrategy,
        Func<TResult> onCurrentConfigurationMixedInstanceTypes,
        Func<TResult> onCurrentConfigurationType,
        Func<TResult> onCurrentOnDemandPrice,
        Func<TResult> onCurrentStandardOneYearNoUpfrontReservedPrice,
        Func<TResult> onCurrentStandardThreeYearNoUpfrontReservedPrice,
        Func<TResult> onCurrentVCpus,
        Func<TResult> onCurrentMemory,
        Func<TResult> onCurrentStorage,
        Func<TResult> onCurrentNetwork,
        Func<TResult> onRecommendationOptionsConfigurationInstanceType,
        Func<TResult> onRecommendationOptionsConfigurationDesiredCapacity,
        Func<TResult> onRecommendationOptionsConfigurationMinSize,
        Func<TResult> onRecommendationOptionsConfigurationMaxSize,
        Func<TResult> onRecommendationOptionsConfigurationEstimatedInstanceHourReductionPercentage,
        Func<TResult> onRecommendationOptionsConfigurationAllocationStrategy,
        Func<TResult> onRecommendationOptionsConfigurationMixedInstanceTypes,
        Func<TResult> onRecommendationOptionsConfigurationType,
        Func<TResult> onRecommendationOptionsProjectedUtilizationMetricsCpuMaximum,
        Func<TResult> onRecommendationOptionsProjectedUtilizationMetricsMemoryMaximum,
        Func<TResult> onRecommendationOptionsPerformanceRisk,
        Func<TResult> onRecommendationOptionsOnDemandPrice,
        Func<TResult> onRecommendationOptionsStandardOneYearNoUpfrontReservedPrice,
        Func<TResult> onRecommendationOptionsStandardThreeYearNoUpfrontReservedPrice,
        Func<TResult> onRecommendationOptionsVcpus,
        Func<TResult> onRecommendationOptionsMemory,
        Func<TResult> onRecommendationOptionsStorage,
        Func<TResult> onRecommendationOptionsNetwork,
        Func<TResult> onLastRefreshTimestamp,
        Func<TResult> onCurrentPerformanceRisk,
        Func<TResult> onRecommendationOptionsSavingsOpportunityPercentage,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsCurrency,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsValue,
        Func<TResult> onEffectiveRecommendationPreferencesCpuVendorArchitectures,
        Func<TResult> onEffectiveRecommendationPreferencesEnhancedInfrastructureMetrics,
        Func<TResult> onEffectiveRecommendationPreferencesInferredWorkloadTypes,
        Func<TResult> onEffectiveRecommendationPreferencesPreferredResources,
        Func<TResult> onEffectiveRecommendationPreferencesLookBackPeriod,
        Func<TResult> onInferredWorkloadTypes,
        Func<TResult> onRecommendationOptionsMigrationEffort,
        Func<TResult> onCurrentInstanceGpuInfo,
        Func<TResult> onRecommendationOptionsInstanceGpuInfo,
        Func<TResult> onUtilizationMetricsGpuPercentageMaximum,
        Func<TResult> onUtilizationMetricsGpuMemoryPercentageMaximum,
        Func<TResult> onRecommendationOptionsProjectedUtilizationMetricsGpuPercentageMaximum,
        Func<TResult> onRecommendationOptionsProjectedUtilizationMetricsGpuMemoryPercentageMaximum,
        Func<TResult> onEffectiveRecommendationPreferencesSavingsEstimationMode,
        Func<TResult> onRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountId => onAccountId(),
            _ when this == AutoScalingGroupArn => onAutoScalingGroupArn(),
            _ when this == AutoScalingGroupName => onAutoScalingGroupName(),
            _ when this == Finding => onFinding(),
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
            _ when this == LookbackPeriodInDays => onLookbackPeriodInDays(),
            _ when this == CurrentConfigurationInstanceType => onCurrentConfigurationInstanceType(),
            _ when this == CurrentConfigurationDesiredCapacity => onCurrentConfigurationDesiredCapacity(),
            _ when this == CurrentConfigurationMinSize => onCurrentConfigurationMinSize(),
            _ when this == CurrentConfigurationMaxSize => onCurrentConfigurationMaxSize(),
            _ when this == CurrentConfigurationAllocationStrategy => onCurrentConfigurationAllocationStrategy(),
            _ when this == CurrentConfigurationMixedInstanceTypes => onCurrentConfigurationMixedInstanceTypes(),
            _ when this == CurrentConfigurationType => onCurrentConfigurationType(),
            _ when this == CurrentOnDemandPrice => onCurrentOnDemandPrice(),
            _ when this ==
                CurrentStandardOneYearNoUpfrontReservedPrice => onCurrentStandardOneYearNoUpfrontReservedPrice(),
            _ when this ==
                CurrentStandardThreeYearNoUpfrontReservedPrice => onCurrentStandardThreeYearNoUpfrontReservedPrice(),
            _ when this == CurrentVCpus => onCurrentVCpus(),
            _ when this == CurrentMemory => onCurrentMemory(),
            _ when this == CurrentStorage => onCurrentStorage(),
            _ when this == CurrentNetwork => onCurrentNetwork(),
            _ when this ==
                RecommendationOptionsConfigurationInstanceType => onRecommendationOptionsConfigurationInstanceType(),
            _ when this ==
                RecommendationOptionsConfigurationDesiredCapacity => onRecommendationOptionsConfigurationDesiredCapacity(),
            _ when this == RecommendationOptionsConfigurationMinSize => onRecommendationOptionsConfigurationMinSize(),
            _ when this == RecommendationOptionsConfigurationMaxSize => onRecommendationOptionsConfigurationMaxSize(),
            _ when this ==
                RecommendationOptionsConfigurationEstimatedInstanceHourReductionPercentage => onRecommendationOptionsConfigurationEstimatedInstanceHourReductionPercentage(),
            _ when this ==
                RecommendationOptionsConfigurationAllocationStrategy => onRecommendationOptionsConfigurationAllocationStrategy(),
            _ when this ==
                RecommendationOptionsConfigurationMixedInstanceTypes => onRecommendationOptionsConfigurationMixedInstanceTypes(),
            _ when this == RecommendationOptionsConfigurationType => onRecommendationOptionsConfigurationType(),
            _ when this ==
                RecommendationOptionsProjectedUtilizationMetricsCpuMaximum => onRecommendationOptionsProjectedUtilizationMetricsCpuMaximum(),
            _ when this ==
                RecommendationOptionsProjectedUtilizationMetricsMemoryMaximum => onRecommendationOptionsProjectedUtilizationMetricsMemoryMaximum(),
            _ when this == RecommendationOptionsPerformanceRisk => onRecommendationOptionsPerformanceRisk(),
            _ when this == RecommendationOptionsOnDemandPrice => onRecommendationOptionsOnDemandPrice(),
            _ when this ==
                RecommendationOptionsStandardOneYearNoUpfrontReservedPrice => onRecommendationOptionsStandardOneYearNoUpfrontReservedPrice(),
            _ when this ==
                RecommendationOptionsStandardThreeYearNoUpfrontReservedPrice => onRecommendationOptionsStandardThreeYearNoUpfrontReservedPrice(),
            _ when this == RecommendationOptionsVcpus => onRecommendationOptionsVcpus(),
            _ when this == RecommendationOptionsMemory => onRecommendationOptionsMemory(),
            _ when this == RecommendationOptionsStorage => onRecommendationOptionsStorage(),
            _ when this == RecommendationOptionsNetwork => onRecommendationOptionsNetwork(),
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
            _ when this ==
                EffectiveRecommendationPreferencesPreferredResources => onEffectiveRecommendationPreferencesPreferredResources(),
            _ when this ==
                EffectiveRecommendationPreferencesLookBackPeriod => onEffectiveRecommendationPreferencesLookBackPeriod(),
            _ when this == InferredWorkloadTypes => onInferredWorkloadTypes(),
            _ when this == RecommendationOptionsMigrationEffort => onRecommendationOptionsMigrationEffort(),
            _ when this == CurrentInstanceGpuInfo => onCurrentInstanceGpuInfo(),
            _ when this == RecommendationOptionsInstanceGpuInfo => onRecommendationOptionsInstanceGpuInfo(),
            _ when this == UtilizationMetricsGpuPercentageMaximum => onUtilizationMetricsGpuPercentageMaximum(),
            _ when this ==
                UtilizationMetricsGpuMemoryPercentageMaximum => onUtilizationMetricsGpuMemoryPercentageMaximum(),
            _ when this ==
                RecommendationOptionsProjectedUtilizationMetricsGpuPercentageMaximum => onRecommendationOptionsProjectedUtilizationMetricsGpuPercentageMaximum(),
            _ when this ==
                RecommendationOptionsProjectedUtilizationMetricsGpuMemoryPercentageMaximum => onRecommendationOptionsProjectedUtilizationMetricsGpuMemoryPercentageMaximum(),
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
        Action onAutoScalingGroupArn,
        Action onAutoScalingGroupName,
        Action onFinding,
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
        Action onLookbackPeriodInDays,
        Action onCurrentConfigurationInstanceType,
        Action onCurrentConfigurationDesiredCapacity,
        Action onCurrentConfigurationMinSize,
        Action onCurrentConfigurationMaxSize,
        Action onCurrentConfigurationAllocationStrategy,
        Action onCurrentConfigurationMixedInstanceTypes,
        Action onCurrentConfigurationType,
        Action onCurrentOnDemandPrice,
        Action onCurrentStandardOneYearNoUpfrontReservedPrice,
        Action onCurrentStandardThreeYearNoUpfrontReservedPrice,
        Action onCurrentVCpus,
        Action onCurrentMemory,
        Action onCurrentStorage,
        Action onCurrentNetwork,
        Action onRecommendationOptionsConfigurationInstanceType,
        Action onRecommendationOptionsConfigurationDesiredCapacity,
        Action onRecommendationOptionsConfigurationMinSize,
        Action onRecommendationOptionsConfigurationMaxSize,
        Action onRecommendationOptionsConfigurationEstimatedInstanceHourReductionPercentage,
        Action onRecommendationOptionsConfigurationAllocationStrategy,
        Action onRecommendationOptionsConfigurationMixedInstanceTypes,
        Action onRecommendationOptionsConfigurationType,
        Action onRecommendationOptionsProjectedUtilizationMetricsCpuMaximum,
        Action onRecommendationOptionsProjectedUtilizationMetricsMemoryMaximum,
        Action onRecommendationOptionsPerformanceRisk,
        Action onRecommendationOptionsOnDemandPrice,
        Action onRecommendationOptionsStandardOneYearNoUpfrontReservedPrice,
        Action onRecommendationOptionsStandardThreeYearNoUpfrontReservedPrice,
        Action onRecommendationOptionsVcpus,
        Action onRecommendationOptionsMemory,
        Action onRecommendationOptionsStorage,
        Action onRecommendationOptionsNetwork,
        Action onLastRefreshTimestamp,
        Action onCurrentPerformanceRisk,
        Action onRecommendationOptionsSavingsOpportunityPercentage,
        Action onRecommendationOptionsEstimatedMonthlySavingsCurrency,
        Action onRecommendationOptionsEstimatedMonthlySavingsValue,
        Action onEffectiveRecommendationPreferencesCpuVendorArchitectures,
        Action onEffectiveRecommendationPreferencesEnhancedInfrastructureMetrics,
        Action onEffectiveRecommendationPreferencesInferredWorkloadTypes,
        Action onEffectiveRecommendationPreferencesPreferredResources,
        Action onEffectiveRecommendationPreferencesLookBackPeriod,
        Action onInferredWorkloadTypes,
        Action onRecommendationOptionsMigrationEffort,
        Action onCurrentInstanceGpuInfo,
        Action onRecommendationOptionsInstanceGpuInfo,
        Action onUtilizationMetricsGpuPercentageMaximum,
        Action onUtilizationMetricsGpuMemoryPercentageMaximum,
        Action onRecommendationOptionsProjectedUtilizationMetricsGpuPercentageMaximum,
        Action onRecommendationOptionsProjectedUtilizationMetricsGpuMemoryPercentageMaximum,
        Action onEffectiveRecommendationPreferencesSavingsEstimationMode,
        Action onRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage,
        Action onRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts,
        Action onRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts,
        Action<string> otherwise)
    {
        if (this == AccountId) onAccountId();
        else if (this == AutoScalingGroupArn) onAutoScalingGroupArn();
        else if (this == AutoScalingGroupName) onAutoScalingGroupName();
        else if (this == Finding) onFinding();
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
        else if (this == LookbackPeriodInDays) onLookbackPeriodInDays();
        else if (this == CurrentConfigurationInstanceType) onCurrentConfigurationInstanceType();
        else if (this == CurrentConfigurationDesiredCapacity) onCurrentConfigurationDesiredCapacity();
        else if (this == CurrentConfigurationMinSize) onCurrentConfigurationMinSize();
        else if (this == CurrentConfigurationMaxSize) onCurrentConfigurationMaxSize();
        else if (this == CurrentConfigurationAllocationStrategy) onCurrentConfigurationAllocationStrategy();
        else if (this == CurrentConfigurationMixedInstanceTypes) onCurrentConfigurationMixedInstanceTypes();
        else if (this == CurrentConfigurationType) onCurrentConfigurationType();
        else if (this == CurrentOnDemandPrice) onCurrentOnDemandPrice();
        else if (this == CurrentStandardOneYearNoUpfrontReservedPrice) onCurrentStandardOneYearNoUpfrontReservedPrice();
        else if (this ==
            CurrentStandardThreeYearNoUpfrontReservedPrice) onCurrentStandardThreeYearNoUpfrontReservedPrice();
        else if (this == CurrentVCpus) onCurrentVCpus();
        else if (this == CurrentMemory) onCurrentMemory();
        else if (this == CurrentStorage) onCurrentStorage();
        else if (this == CurrentNetwork) onCurrentNetwork();
        else if (this ==
            RecommendationOptionsConfigurationInstanceType) onRecommendationOptionsConfigurationInstanceType();
        else if (this ==
            RecommendationOptionsConfigurationDesiredCapacity) onRecommendationOptionsConfigurationDesiredCapacity();
        else if (this == RecommendationOptionsConfigurationMinSize) onRecommendationOptionsConfigurationMinSize();
        else if (this == RecommendationOptionsConfigurationMaxSize) onRecommendationOptionsConfigurationMaxSize();
        else if (this ==
            RecommendationOptionsConfigurationEstimatedInstanceHourReductionPercentage) onRecommendationOptionsConfigurationEstimatedInstanceHourReductionPercentage();
        else if (this ==
            RecommendationOptionsConfigurationAllocationStrategy) onRecommendationOptionsConfigurationAllocationStrategy();
        else if (this ==
            RecommendationOptionsConfigurationMixedInstanceTypes) onRecommendationOptionsConfigurationMixedInstanceTypes();
        else if (this == RecommendationOptionsConfigurationType) onRecommendationOptionsConfigurationType();
        else if (this ==
            RecommendationOptionsProjectedUtilizationMetricsCpuMaximum) onRecommendationOptionsProjectedUtilizationMetricsCpuMaximum();
        else if (this ==
            RecommendationOptionsProjectedUtilizationMetricsMemoryMaximum) onRecommendationOptionsProjectedUtilizationMetricsMemoryMaximum();
        else if (this == RecommendationOptionsPerformanceRisk) onRecommendationOptionsPerformanceRisk();
        else if (this == RecommendationOptionsOnDemandPrice) onRecommendationOptionsOnDemandPrice();
        else if (this ==
            RecommendationOptionsStandardOneYearNoUpfrontReservedPrice) onRecommendationOptionsStandardOneYearNoUpfrontReservedPrice();
        else if (this ==
            RecommendationOptionsStandardThreeYearNoUpfrontReservedPrice) onRecommendationOptionsStandardThreeYearNoUpfrontReservedPrice();
        else if (this == RecommendationOptionsVcpus) onRecommendationOptionsVcpus();
        else if (this == RecommendationOptionsMemory) onRecommendationOptionsMemory();
        else if (this == RecommendationOptionsStorage) onRecommendationOptionsStorage();
        else if (this == RecommendationOptionsNetwork) onRecommendationOptionsNetwork();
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
        else if (this ==
            EffectiveRecommendationPreferencesPreferredResources) onEffectiveRecommendationPreferencesPreferredResources();
        else if (this ==
            EffectiveRecommendationPreferencesLookBackPeriod) onEffectiveRecommendationPreferencesLookBackPeriod();
        else if (this == InferredWorkloadTypes) onInferredWorkloadTypes();
        else if (this == RecommendationOptionsMigrationEffort) onRecommendationOptionsMigrationEffort();
        else if (this == CurrentInstanceGpuInfo) onCurrentInstanceGpuInfo();
        else if (this == RecommendationOptionsInstanceGpuInfo) onRecommendationOptionsInstanceGpuInfo();
        else if (this == UtilizationMetricsGpuPercentageMaximum) onUtilizationMetricsGpuPercentageMaximum();
        else if (this == UtilizationMetricsGpuMemoryPercentageMaximum) onUtilizationMetricsGpuMemoryPercentageMaximum();
        else if (this ==
            RecommendationOptionsProjectedUtilizationMetricsGpuPercentageMaximum) onRecommendationOptionsProjectedUtilizationMetricsGpuPercentageMaximum();
        else if (this ==
            RecommendationOptionsProjectedUtilizationMetricsGpuMemoryPercentageMaximum) onRecommendationOptionsProjectedUtilizationMetricsGpuMemoryPercentageMaximum();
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
