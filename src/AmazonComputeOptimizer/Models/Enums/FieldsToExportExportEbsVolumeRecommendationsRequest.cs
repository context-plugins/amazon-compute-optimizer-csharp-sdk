using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FieldsToExportExportEbsVolumeRecommendationsRequest>))]
public sealed class FieldsToExportExportEbsVolumeRecommendationsRequest : OpenStringEnum<FieldsToExportExportEbsVolumeRecommendationsRequest>
{
    private FieldsToExportExportEbsVolumeRecommendationsRequest(string value) : base(value)
    {
    }

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest AccountId = new("AccountId");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest VolumeArn = new("VolumeArn");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest Finding = new("Finding");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest UtilizationMetricsVolumeReadOpsPerSecondMaximum = new(
        "UtilizationMetricsVolumeReadOpsPerSecondMaximum");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest UtilizationMetricsVolumeWriteOpsPerSecondMaximum = new(
        "UtilizationMetricsVolumeWriteOpsPerSecondMaximum");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest UtilizationMetricsVolumeReadBytesPerSecondMaximum = new(
        "UtilizationMetricsVolumeReadBytesPerSecondMaximum");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest UtilizationMetricsVolumeWriteBytesPerSecondMaximum = new(
        "UtilizationMetricsVolumeWriteBytesPerSecondMaximum");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest UtilizationMetricsVolumeIopsExceededMaximum = new(
        "UtilizationMetricsVolumeIOPSExceededMaximum");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest UtilizationMetricsVolumeThroughputExceededMaximum = new(
        "UtilizationMetricsVolumeThroughputExceededMaximum");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest LookbackPeriodInDays = new(
        "LookbackPeriodInDays");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest CurrentConfigurationVolumeType = new(
        "CurrentConfigurationVolumeType");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest CurrentConfigurationVolumeBaselineIops = new(
        "CurrentConfigurationVolumeBaselineIOPS");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest CurrentConfigurationVolumeBaselineThroughput = new(
        "CurrentConfigurationVolumeBaselineThroughput");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest CurrentConfigurationVolumeBurstIops = new(
        "CurrentConfigurationVolumeBurstIOPS");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest CurrentConfigurationVolumeBurstThroughput = new(
        "CurrentConfigurationVolumeBurstThroughput");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest CurrentConfigurationVolumeSize = new(
        "CurrentConfigurationVolumeSize");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest CurrentMonthlyPrice = new(
        "CurrentMonthlyPrice");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest RecommendationOptionsConfigurationVolumeType = new(
        "RecommendationOptionsConfigurationVolumeType");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest RecommendationOptionsConfigurationVolumeBaselineIops = new(
        "RecommendationOptionsConfigurationVolumeBaselineIOPS");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest RecommendationOptionsConfigurationVolumeBaselineThroughput = new(
        "RecommendationOptionsConfigurationVolumeBaselineThroughput");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest RecommendationOptionsConfigurationVolumeBurstIops = new(
        "RecommendationOptionsConfigurationVolumeBurstIOPS");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest RecommendationOptionsConfigurationVolumeBurstThroughput = new(
        "RecommendationOptionsConfigurationVolumeBurstThroughput");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest RecommendationOptionsConfigurationVolumeSize = new(
        "RecommendationOptionsConfigurationVolumeSize");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest RecommendationOptionsMonthlyPrice = new(
        "RecommendationOptionsMonthlyPrice");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest RecommendationOptionsPerformanceRisk = new(
        "RecommendationOptionsPerformanceRisk");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest LastRefreshTimestamp = new(
        "LastRefreshTimestamp");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest CurrentPerformanceRisk = new(
        "CurrentPerformanceRisk");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest RecommendationOptionsSavingsOpportunityPercentage = new(
        "RecommendationOptionsSavingsOpportunityPercentage");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest RecommendationOptionsEstimatedMonthlySavingsCurrency = new(
        "RecommendationOptionsEstimatedMonthlySavingsCurrency");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest RecommendationOptionsEstimatedMonthlySavingsValue = new(
        "RecommendationOptionsEstimatedMonthlySavingsValue");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest Tags = new("Tags");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest RootVolume = new("RootVolume");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest CurrentConfigurationRootVolume = new(
        "CurrentConfigurationRootVolume");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest EffectiveRecommendationPreferencesSavingsEstimationMode = new(
        "EffectiveRecommendationPreferencesSavingsEstimationMode");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest RecommendationOptionsSavingsOpportunityAfterDiscountsPercentage = new(
        "RecommendationOptionsSavingsOpportunityAfterDiscountsPercentage");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest RecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts = new(
        "RecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest RecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts = new(
        "RecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts");

    public static readonly FieldsToExportExportEbsVolumeRecommendationsRequest EffectiveRecommendationPreferencesLookBackPeriod = new(
        "EffectiveRecommendationPreferencesLookBackPeriod");

    public TResult Match<TResult>(Func<TResult> onAccountId,
        Func<TResult> onVolumeArn,
        Func<TResult> onFinding,
        Func<TResult> onUtilizationMetricsVolumeReadOpsPerSecondMaximum,
        Func<TResult> onUtilizationMetricsVolumeWriteOpsPerSecondMaximum,
        Func<TResult> onUtilizationMetricsVolumeReadBytesPerSecondMaximum,
        Func<TResult> onUtilizationMetricsVolumeWriteBytesPerSecondMaximum,
        Func<TResult> onUtilizationMetricsVolumeIopsExceededMaximum,
        Func<TResult> onUtilizationMetricsVolumeThroughputExceededMaximum,
        Func<TResult> onLookbackPeriodInDays,
        Func<TResult> onCurrentConfigurationVolumeType,
        Func<TResult> onCurrentConfigurationVolumeBaselineIops,
        Func<TResult> onCurrentConfigurationVolumeBaselineThroughput,
        Func<TResult> onCurrentConfigurationVolumeBurstIops,
        Func<TResult> onCurrentConfigurationVolumeBurstThroughput,
        Func<TResult> onCurrentConfigurationVolumeSize,
        Func<TResult> onCurrentMonthlyPrice,
        Func<TResult> onRecommendationOptionsConfigurationVolumeType,
        Func<TResult> onRecommendationOptionsConfigurationVolumeBaselineIops,
        Func<TResult> onRecommendationOptionsConfigurationVolumeBaselineThroughput,
        Func<TResult> onRecommendationOptionsConfigurationVolumeBurstIops,
        Func<TResult> onRecommendationOptionsConfigurationVolumeBurstThroughput,
        Func<TResult> onRecommendationOptionsConfigurationVolumeSize,
        Func<TResult> onRecommendationOptionsMonthlyPrice,
        Func<TResult> onRecommendationOptionsPerformanceRisk,
        Func<TResult> onLastRefreshTimestamp,
        Func<TResult> onCurrentPerformanceRisk,
        Func<TResult> onRecommendationOptionsSavingsOpportunityPercentage,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsCurrency,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsValue,
        Func<TResult> onTags,
        Func<TResult> onRootVolume,
        Func<TResult> onCurrentConfigurationRootVolume,
        Func<TResult> onEffectiveRecommendationPreferencesSavingsEstimationMode,
        Func<TResult> onRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts,
        Func<TResult> onEffectiveRecommendationPreferencesLookBackPeriod,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountId => onAccountId(),
            _ when this == VolumeArn => onVolumeArn(),
            _ when this == Finding => onFinding(),
            _ when this ==
                UtilizationMetricsVolumeReadOpsPerSecondMaximum => onUtilizationMetricsVolumeReadOpsPerSecondMaximum(),
            _ when this ==
                UtilizationMetricsVolumeWriteOpsPerSecondMaximum => onUtilizationMetricsVolumeWriteOpsPerSecondMaximum(),
            _ when this ==
                UtilizationMetricsVolumeReadBytesPerSecondMaximum => onUtilizationMetricsVolumeReadBytesPerSecondMaximum(),
            _ when this ==
                UtilizationMetricsVolumeWriteBytesPerSecondMaximum => onUtilizationMetricsVolumeWriteBytesPerSecondMaximum(),
            _ when this ==
                UtilizationMetricsVolumeIopsExceededMaximum => onUtilizationMetricsVolumeIopsExceededMaximum(),
            _ when this ==
                UtilizationMetricsVolumeThroughputExceededMaximum => onUtilizationMetricsVolumeThroughputExceededMaximum(),
            _ when this == LookbackPeriodInDays => onLookbackPeriodInDays(),
            _ when this == CurrentConfigurationVolumeType => onCurrentConfigurationVolumeType(),
            _ when this == CurrentConfigurationVolumeBaselineIops => onCurrentConfigurationVolumeBaselineIops(),
            _ when this ==
                CurrentConfigurationVolumeBaselineThroughput => onCurrentConfigurationVolumeBaselineThroughput(),
            _ when this == CurrentConfigurationVolumeBurstIops => onCurrentConfigurationVolumeBurstIops(),
            _ when this == CurrentConfigurationVolumeBurstThroughput => onCurrentConfigurationVolumeBurstThroughput(),
            _ when this == CurrentConfigurationVolumeSize => onCurrentConfigurationVolumeSize(),
            _ when this == CurrentMonthlyPrice => onCurrentMonthlyPrice(),
            _ when this ==
                RecommendationOptionsConfigurationVolumeType => onRecommendationOptionsConfigurationVolumeType(),
            _ when this ==
                RecommendationOptionsConfigurationVolumeBaselineIops => onRecommendationOptionsConfigurationVolumeBaselineIops(),
            _ when this ==
                RecommendationOptionsConfigurationVolumeBaselineThroughput => onRecommendationOptionsConfigurationVolumeBaselineThroughput(),
            _ when this ==
                RecommendationOptionsConfigurationVolumeBurstIops => onRecommendationOptionsConfigurationVolumeBurstIops(),
            _ when this ==
                RecommendationOptionsConfigurationVolumeBurstThroughput => onRecommendationOptionsConfigurationVolumeBurstThroughput(),
            _ when this ==
                RecommendationOptionsConfigurationVolumeSize => onRecommendationOptionsConfigurationVolumeSize(),
            _ when this == RecommendationOptionsMonthlyPrice => onRecommendationOptionsMonthlyPrice(),
            _ when this == RecommendationOptionsPerformanceRisk => onRecommendationOptionsPerformanceRisk(),
            _ when this == LastRefreshTimestamp => onLastRefreshTimestamp(),
            _ when this == CurrentPerformanceRisk => onCurrentPerformanceRisk(),
            _ when this ==
                RecommendationOptionsSavingsOpportunityPercentage => onRecommendationOptionsSavingsOpportunityPercentage(),
            _ when this ==
                RecommendationOptionsEstimatedMonthlySavingsCurrency => onRecommendationOptionsEstimatedMonthlySavingsCurrency(),
            _ when this ==
                RecommendationOptionsEstimatedMonthlySavingsValue => onRecommendationOptionsEstimatedMonthlySavingsValue(),
            _ when this == Tags => onTags(),
            _ when this == RootVolume => onRootVolume(),
            _ when this == CurrentConfigurationRootVolume => onCurrentConfigurationRootVolume(),
            _ when this ==
                EffectiveRecommendationPreferencesSavingsEstimationMode => onEffectiveRecommendationPreferencesSavingsEstimationMode(),
            _ when this ==
                RecommendationOptionsSavingsOpportunityAfterDiscountsPercentage => onRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage(),
            _ when this ==
                RecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts => onRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts(),
            _ when this ==
                RecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts => onRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts(),
            _ when this ==
                EffectiveRecommendationPreferencesLookBackPeriod => onEffectiveRecommendationPreferencesLookBackPeriod(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccountId,
        Action onVolumeArn,
        Action onFinding,
        Action onUtilizationMetricsVolumeReadOpsPerSecondMaximum,
        Action onUtilizationMetricsVolumeWriteOpsPerSecondMaximum,
        Action onUtilizationMetricsVolumeReadBytesPerSecondMaximum,
        Action onUtilizationMetricsVolumeWriteBytesPerSecondMaximum,
        Action onUtilizationMetricsVolumeIopsExceededMaximum,
        Action onUtilizationMetricsVolumeThroughputExceededMaximum,
        Action onLookbackPeriodInDays,
        Action onCurrentConfigurationVolumeType,
        Action onCurrentConfigurationVolumeBaselineIops,
        Action onCurrentConfigurationVolumeBaselineThroughput,
        Action onCurrentConfigurationVolumeBurstIops,
        Action onCurrentConfigurationVolumeBurstThroughput,
        Action onCurrentConfigurationVolumeSize,
        Action onCurrentMonthlyPrice,
        Action onRecommendationOptionsConfigurationVolumeType,
        Action onRecommendationOptionsConfigurationVolumeBaselineIops,
        Action onRecommendationOptionsConfigurationVolumeBaselineThroughput,
        Action onRecommendationOptionsConfigurationVolumeBurstIops,
        Action onRecommendationOptionsConfigurationVolumeBurstThroughput,
        Action onRecommendationOptionsConfigurationVolumeSize,
        Action onRecommendationOptionsMonthlyPrice,
        Action onRecommendationOptionsPerformanceRisk,
        Action onLastRefreshTimestamp,
        Action onCurrentPerformanceRisk,
        Action onRecommendationOptionsSavingsOpportunityPercentage,
        Action onRecommendationOptionsEstimatedMonthlySavingsCurrency,
        Action onRecommendationOptionsEstimatedMonthlySavingsValue,
        Action onTags,
        Action onRootVolume,
        Action onCurrentConfigurationRootVolume,
        Action onEffectiveRecommendationPreferencesSavingsEstimationMode,
        Action onRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage,
        Action onRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts,
        Action onRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts,
        Action onEffectiveRecommendationPreferencesLookBackPeriod,
        Action<string> otherwise)
    {
        if (this == AccountId) onAccountId();
        else if (this == VolumeArn) onVolumeArn();
        else if (this == Finding) onFinding();
        else if (this ==
            UtilizationMetricsVolumeReadOpsPerSecondMaximum) onUtilizationMetricsVolumeReadOpsPerSecondMaximum();
        else if (this ==
            UtilizationMetricsVolumeWriteOpsPerSecondMaximum) onUtilizationMetricsVolumeWriteOpsPerSecondMaximum();
        else if (this ==
            UtilizationMetricsVolumeReadBytesPerSecondMaximum) onUtilizationMetricsVolumeReadBytesPerSecondMaximum();
        else if (this ==
            UtilizationMetricsVolumeWriteBytesPerSecondMaximum) onUtilizationMetricsVolumeWriteBytesPerSecondMaximum();
        else if (this == UtilizationMetricsVolumeIopsExceededMaximum) onUtilizationMetricsVolumeIopsExceededMaximum();
        else if (this ==
            UtilizationMetricsVolumeThroughputExceededMaximum) onUtilizationMetricsVolumeThroughputExceededMaximum();
        else if (this == LookbackPeriodInDays) onLookbackPeriodInDays();
        else if (this == CurrentConfigurationVolumeType) onCurrentConfigurationVolumeType();
        else if (this == CurrentConfigurationVolumeBaselineIops) onCurrentConfigurationVolumeBaselineIops();
        else if (this == CurrentConfigurationVolumeBaselineThroughput) onCurrentConfigurationVolumeBaselineThroughput();
        else if (this == CurrentConfigurationVolumeBurstIops) onCurrentConfigurationVolumeBurstIops();
        else if (this == CurrentConfigurationVolumeBurstThroughput) onCurrentConfigurationVolumeBurstThroughput();
        else if (this == CurrentConfigurationVolumeSize) onCurrentConfigurationVolumeSize();
        else if (this == CurrentMonthlyPrice) onCurrentMonthlyPrice();
        else if (this == RecommendationOptionsConfigurationVolumeType) onRecommendationOptionsConfigurationVolumeType();
        else if (this ==
            RecommendationOptionsConfigurationVolumeBaselineIops) onRecommendationOptionsConfigurationVolumeBaselineIops();
        else if (this ==
            RecommendationOptionsConfigurationVolumeBaselineThroughput) onRecommendationOptionsConfigurationVolumeBaselineThroughput();
        else if (this ==
            RecommendationOptionsConfigurationVolumeBurstIops) onRecommendationOptionsConfigurationVolumeBurstIops();
        else if (this ==
            RecommendationOptionsConfigurationVolumeBurstThroughput) onRecommendationOptionsConfigurationVolumeBurstThroughput();
        else if (this == RecommendationOptionsConfigurationVolumeSize) onRecommendationOptionsConfigurationVolumeSize();
        else if (this == RecommendationOptionsMonthlyPrice) onRecommendationOptionsMonthlyPrice();
        else if (this == RecommendationOptionsPerformanceRisk) onRecommendationOptionsPerformanceRisk();
        else if (this == LastRefreshTimestamp) onLastRefreshTimestamp();
        else if (this == CurrentPerformanceRisk) onCurrentPerformanceRisk();
        else if (this ==
            RecommendationOptionsSavingsOpportunityPercentage) onRecommendationOptionsSavingsOpportunityPercentage();
        else if (this ==
            RecommendationOptionsEstimatedMonthlySavingsCurrency) onRecommendationOptionsEstimatedMonthlySavingsCurrency();
        else if (this ==
            RecommendationOptionsEstimatedMonthlySavingsValue) onRecommendationOptionsEstimatedMonthlySavingsValue();
        else if (this == Tags) onTags();
        else if (this == RootVolume) onRootVolume();
        else if (this == CurrentConfigurationRootVolume) onCurrentConfigurationRootVolume();
        else if (this ==
            EffectiveRecommendationPreferencesSavingsEstimationMode) onEffectiveRecommendationPreferencesSavingsEstimationMode();
        else if (this ==
            RecommendationOptionsSavingsOpportunityAfterDiscountsPercentage) onRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage();
        else if (this ==
            RecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts) onRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts();
        else if (this ==
            RecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts) onRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts();
        else if (this ==
            EffectiveRecommendationPreferencesLookBackPeriod) onEffectiveRecommendationPreferencesLookBackPeriod();
        else otherwise(Value);
    }
}
