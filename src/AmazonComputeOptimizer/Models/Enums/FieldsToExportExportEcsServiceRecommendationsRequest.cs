using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FieldsToExportExportEcsServiceRecommendationsRequest>))]
public sealed class FieldsToExportExportEcsServiceRecommendationsRequest : OpenStringEnum<FieldsToExportExportEcsServiceRecommendationsRequest>
{
    private FieldsToExportExportEcsServiceRecommendationsRequest(string value) : base(value)
    {
    }

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest AccountId = new("AccountId");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest ServiceArn = new("ServiceArn");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest LookbackPeriodInDays = new(
        "LookbackPeriodInDays");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest LastRefreshTimestamp = new(
        "LastRefreshTimestamp");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest LaunchType = new("LaunchType");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest CurrentPerformanceRisk = new(
        "CurrentPerformanceRisk");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest CurrentServiceConfigurationMemory = new(
        "CurrentServiceConfigurationMemory");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest CurrentServiceConfigurationCpu = new(
        "CurrentServiceConfigurationCpu");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest CurrentServiceConfigurationTaskDefinitionArn = new(
        "CurrentServiceConfigurationTaskDefinitionArn");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest CurrentServiceConfigurationAutoScalingConfiguration = new(
        "CurrentServiceConfigurationAutoScalingConfiguration");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest CurrentServiceContainerConfigurations = new(
        "CurrentServiceContainerConfigurations");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest UtilizationMetricsCpuMaximum = new(
        "UtilizationMetricsCpuMaximum");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest UtilizationMetricsMemoryMaximum = new(
        "UtilizationMetricsMemoryMaximum");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest Finding = new("Finding");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest FindingReasonCodes = new(
        "FindingReasonCodes");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest RecommendationOptionsMemory = new(
        "RecommendationOptionsMemory");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest RecommendationOptionsCpu = new(
        "RecommendationOptionsCpu");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest RecommendationOptionsSavingsOpportunityPercentage = new(
        "RecommendationOptionsSavingsOpportunityPercentage");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest RecommendationOptionsEstimatedMonthlySavingsCurrency = new(
        "RecommendationOptionsEstimatedMonthlySavingsCurrency");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest RecommendationOptionsEstimatedMonthlySavingsValue = new(
        "RecommendationOptionsEstimatedMonthlySavingsValue");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest RecommendationOptionsContainerRecommendations = new(
        "RecommendationOptionsContainerRecommendations");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest RecommendationOptionsProjectedUtilizationMetricsCpuMaximum = new(
        "RecommendationOptionsProjectedUtilizationMetricsCpuMaximum");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest RecommendationOptionsProjectedUtilizationMetricsMemoryMaximum = new(
        "RecommendationOptionsProjectedUtilizationMetricsMemoryMaximum");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest Tags = new("Tags");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest EffectiveRecommendationPreferencesSavingsEstimationMode = new(
        "EffectiveRecommendationPreferencesSavingsEstimationMode");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest RecommendationOptionsSavingsOpportunityAfterDiscountsPercentage = new(
        "RecommendationOptionsSavingsOpportunityAfterDiscountsPercentage");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest RecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts = new(
        "RecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest RecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts = new(
        "RecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts");

    public static readonly FieldsToExportExportEcsServiceRecommendationsRequest EffectiveRecommendationPreferencesLookBackPeriod = new(
        "EffectiveRecommendationPreferencesLookBackPeriod");

    public TResult Match<TResult>(Func<TResult> onAccountId,
        Func<TResult> onServiceArn,
        Func<TResult> onLookbackPeriodInDays,
        Func<TResult> onLastRefreshTimestamp,
        Func<TResult> onLaunchType,
        Func<TResult> onCurrentPerformanceRisk,
        Func<TResult> onCurrentServiceConfigurationMemory,
        Func<TResult> onCurrentServiceConfigurationCpu,
        Func<TResult> onCurrentServiceConfigurationTaskDefinitionArn,
        Func<TResult> onCurrentServiceConfigurationAutoScalingConfiguration,
        Func<TResult> onCurrentServiceContainerConfigurations,
        Func<TResult> onUtilizationMetricsCpuMaximum,
        Func<TResult> onUtilizationMetricsMemoryMaximum,
        Func<TResult> onFinding,
        Func<TResult> onFindingReasonCodes,
        Func<TResult> onRecommendationOptionsMemory,
        Func<TResult> onRecommendationOptionsCpu,
        Func<TResult> onRecommendationOptionsSavingsOpportunityPercentage,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsCurrency,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsValue,
        Func<TResult> onRecommendationOptionsContainerRecommendations,
        Func<TResult> onRecommendationOptionsProjectedUtilizationMetricsCpuMaximum,
        Func<TResult> onRecommendationOptionsProjectedUtilizationMetricsMemoryMaximum,
        Func<TResult> onTags,
        Func<TResult> onEffectiveRecommendationPreferencesSavingsEstimationMode,
        Func<TResult> onRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts,
        Func<TResult> onEffectiveRecommendationPreferencesLookBackPeriod,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountId => onAccountId(),
            _ when this == ServiceArn => onServiceArn(),
            _ when this == LookbackPeriodInDays => onLookbackPeriodInDays(),
            _ when this == LastRefreshTimestamp => onLastRefreshTimestamp(),
            _ when this == LaunchType => onLaunchType(),
            _ when this == CurrentPerformanceRisk => onCurrentPerformanceRisk(),
            _ when this == CurrentServiceConfigurationMemory => onCurrentServiceConfigurationMemory(),
            _ when this == CurrentServiceConfigurationCpu => onCurrentServiceConfigurationCpu(),
            _ when this ==
                CurrentServiceConfigurationTaskDefinitionArn => onCurrentServiceConfigurationTaskDefinitionArn(),
            _ when this ==
                CurrentServiceConfigurationAutoScalingConfiguration => onCurrentServiceConfigurationAutoScalingConfiguration(),
            _ when this == CurrentServiceContainerConfigurations => onCurrentServiceContainerConfigurations(),
            _ when this == UtilizationMetricsCpuMaximum => onUtilizationMetricsCpuMaximum(),
            _ when this == UtilizationMetricsMemoryMaximum => onUtilizationMetricsMemoryMaximum(),
            _ when this == Finding => onFinding(),
            _ when this == FindingReasonCodes => onFindingReasonCodes(),
            _ when this == RecommendationOptionsMemory => onRecommendationOptionsMemory(),
            _ when this == RecommendationOptionsCpu => onRecommendationOptionsCpu(),
            _ when this ==
                RecommendationOptionsSavingsOpportunityPercentage => onRecommendationOptionsSavingsOpportunityPercentage(),
            _ when this ==
                RecommendationOptionsEstimatedMonthlySavingsCurrency => onRecommendationOptionsEstimatedMonthlySavingsCurrency(),
            _ when this ==
                RecommendationOptionsEstimatedMonthlySavingsValue => onRecommendationOptionsEstimatedMonthlySavingsValue(),
            _ when this ==
                RecommendationOptionsContainerRecommendations => onRecommendationOptionsContainerRecommendations(),
            _ when this ==
                RecommendationOptionsProjectedUtilizationMetricsCpuMaximum => onRecommendationOptionsProjectedUtilizationMetricsCpuMaximum(),
            _ when this ==
                RecommendationOptionsProjectedUtilizationMetricsMemoryMaximum => onRecommendationOptionsProjectedUtilizationMetricsMemoryMaximum(),
            _ when this == Tags => onTags(),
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
        Action onServiceArn,
        Action onLookbackPeriodInDays,
        Action onLastRefreshTimestamp,
        Action onLaunchType,
        Action onCurrentPerformanceRisk,
        Action onCurrentServiceConfigurationMemory,
        Action onCurrentServiceConfigurationCpu,
        Action onCurrentServiceConfigurationTaskDefinitionArn,
        Action onCurrentServiceConfigurationAutoScalingConfiguration,
        Action onCurrentServiceContainerConfigurations,
        Action onUtilizationMetricsCpuMaximum,
        Action onUtilizationMetricsMemoryMaximum,
        Action onFinding,
        Action onFindingReasonCodes,
        Action onRecommendationOptionsMemory,
        Action onRecommendationOptionsCpu,
        Action onRecommendationOptionsSavingsOpportunityPercentage,
        Action onRecommendationOptionsEstimatedMonthlySavingsCurrency,
        Action onRecommendationOptionsEstimatedMonthlySavingsValue,
        Action onRecommendationOptionsContainerRecommendations,
        Action onRecommendationOptionsProjectedUtilizationMetricsCpuMaximum,
        Action onRecommendationOptionsProjectedUtilizationMetricsMemoryMaximum,
        Action onTags,
        Action onEffectiveRecommendationPreferencesSavingsEstimationMode,
        Action onRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage,
        Action onRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts,
        Action onRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts,
        Action onEffectiveRecommendationPreferencesLookBackPeriod,
        Action<string> otherwise)
    {
        if (this == AccountId) onAccountId();
        else if (this == ServiceArn) onServiceArn();
        else if (this == LookbackPeriodInDays) onLookbackPeriodInDays();
        else if (this == LastRefreshTimestamp) onLastRefreshTimestamp();
        else if (this == LaunchType) onLaunchType();
        else if (this == CurrentPerformanceRisk) onCurrentPerformanceRisk();
        else if (this == CurrentServiceConfigurationMemory) onCurrentServiceConfigurationMemory();
        else if (this == CurrentServiceConfigurationCpu) onCurrentServiceConfigurationCpu();
        else if (this == CurrentServiceConfigurationTaskDefinitionArn) onCurrentServiceConfigurationTaskDefinitionArn();
        else if (this ==
            CurrentServiceConfigurationAutoScalingConfiguration) onCurrentServiceConfigurationAutoScalingConfiguration();
        else if (this == CurrentServiceContainerConfigurations) onCurrentServiceContainerConfigurations();
        else if (this == UtilizationMetricsCpuMaximum) onUtilizationMetricsCpuMaximum();
        else if (this == UtilizationMetricsMemoryMaximum) onUtilizationMetricsMemoryMaximum();
        else if (this == Finding) onFinding();
        else if (this == FindingReasonCodes) onFindingReasonCodes();
        else if (this == RecommendationOptionsMemory) onRecommendationOptionsMemory();
        else if (this == RecommendationOptionsCpu) onRecommendationOptionsCpu();
        else if (this ==
            RecommendationOptionsSavingsOpportunityPercentage) onRecommendationOptionsSavingsOpportunityPercentage();
        else if (this ==
            RecommendationOptionsEstimatedMonthlySavingsCurrency) onRecommendationOptionsEstimatedMonthlySavingsCurrency();
        else if (this ==
            RecommendationOptionsEstimatedMonthlySavingsValue) onRecommendationOptionsEstimatedMonthlySavingsValue();
        else if (this ==
            RecommendationOptionsContainerRecommendations) onRecommendationOptionsContainerRecommendations();
        else if (this ==
            RecommendationOptionsProjectedUtilizationMetricsCpuMaximum) onRecommendationOptionsProjectedUtilizationMetricsCpuMaximum();
        else if (this ==
            RecommendationOptionsProjectedUtilizationMetricsMemoryMaximum) onRecommendationOptionsProjectedUtilizationMetricsMemoryMaximum();
        else if (this == Tags) onTags();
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
