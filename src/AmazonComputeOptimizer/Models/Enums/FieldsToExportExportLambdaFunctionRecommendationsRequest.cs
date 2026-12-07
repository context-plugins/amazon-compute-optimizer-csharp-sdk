using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FieldsToExportExportLambdaFunctionRecommendationsRequest>))]
public sealed class FieldsToExportExportLambdaFunctionRecommendationsRequest : OpenStringEnum<FieldsToExportExportLambdaFunctionRecommendationsRequest>
{
    private FieldsToExportExportLambdaFunctionRecommendationsRequest(string value) : base(value)
    {
    }

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest AccountId = new("AccountId");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest FunctionArn = new("FunctionArn");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest FunctionVersion = new(
        "FunctionVersion");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest Finding = new("Finding");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest FindingReasonCodes = new(
        "FindingReasonCodes");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest NumberOfInvocations = new(
        "NumberOfInvocations");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest UtilizationMetricsDurationMaximum = new(
        "UtilizationMetricsDurationMaximum");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest UtilizationMetricsDurationAverage = new(
        "UtilizationMetricsDurationAverage");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest UtilizationMetricsMemoryMaximum = new(
        "UtilizationMetricsMemoryMaximum");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest UtilizationMetricsMemoryAverage = new(
        "UtilizationMetricsMemoryAverage");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest LookbackPeriodInDays = new(
        "LookbackPeriodInDays");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest CurrentConfigurationMemorySize = new(
        "CurrentConfigurationMemorySize");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest CurrentConfigurationTimeout = new(
        "CurrentConfigurationTimeout");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest CurrentCostTotal = new(
        "CurrentCostTotal");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest CurrentCostAverage = new(
        "CurrentCostAverage");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest RecommendationOptionsConfigurationMemorySize = new(
        "RecommendationOptionsConfigurationMemorySize");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest RecommendationOptionsCostLow = new(
        "RecommendationOptionsCostLow");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest RecommendationOptionsCostHigh = new(
        "RecommendationOptionsCostHigh");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest RecommendationOptionsProjectedUtilizationMetricsDurationLowerBound = new(
        "RecommendationOptionsProjectedUtilizationMetricsDurationLowerBound");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest RecommendationOptionsProjectedUtilizationMetricsDurationUpperBound = new(
        "RecommendationOptionsProjectedUtilizationMetricsDurationUpperBound");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest RecommendationOptionsProjectedUtilizationMetricsDurationExpected = new(
        "RecommendationOptionsProjectedUtilizationMetricsDurationExpected");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest LastRefreshTimestamp = new(
        "LastRefreshTimestamp");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest CurrentPerformanceRisk = new(
        "CurrentPerformanceRisk");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest RecommendationOptionsSavingsOpportunityPercentage = new(
        "RecommendationOptionsSavingsOpportunityPercentage");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest RecommendationOptionsEstimatedMonthlySavingsCurrency = new(
        "RecommendationOptionsEstimatedMonthlySavingsCurrency");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest RecommendationOptionsEstimatedMonthlySavingsValue = new(
        "RecommendationOptionsEstimatedMonthlySavingsValue");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest Tags = new("Tags");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest EffectiveRecommendationPreferencesSavingsEstimationMode = new(
        "EffectiveRecommendationPreferencesSavingsEstimationMode");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest RecommendationOptionsSavingsOpportunityAfterDiscountsPercentage = new(
        "RecommendationOptionsSavingsOpportunityAfterDiscountsPercentage");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest RecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts = new(
        "RecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts");

    public static readonly FieldsToExportExportLambdaFunctionRecommendationsRequest RecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts = new(
        "RecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts");

    public TResult Match<TResult>(Func<TResult> onAccountId,
        Func<TResult> onFunctionArn,
        Func<TResult> onFunctionVersion,
        Func<TResult> onFinding,
        Func<TResult> onFindingReasonCodes,
        Func<TResult> onNumberOfInvocations,
        Func<TResult> onUtilizationMetricsDurationMaximum,
        Func<TResult> onUtilizationMetricsDurationAverage,
        Func<TResult> onUtilizationMetricsMemoryMaximum,
        Func<TResult> onUtilizationMetricsMemoryAverage,
        Func<TResult> onLookbackPeriodInDays,
        Func<TResult> onCurrentConfigurationMemorySize,
        Func<TResult> onCurrentConfigurationTimeout,
        Func<TResult> onCurrentCostTotal,
        Func<TResult> onCurrentCostAverage,
        Func<TResult> onRecommendationOptionsConfigurationMemorySize,
        Func<TResult> onRecommendationOptionsCostLow,
        Func<TResult> onRecommendationOptionsCostHigh,
        Func<TResult> onRecommendationOptionsProjectedUtilizationMetricsDurationLowerBound,
        Func<TResult> onRecommendationOptionsProjectedUtilizationMetricsDurationUpperBound,
        Func<TResult> onRecommendationOptionsProjectedUtilizationMetricsDurationExpected,
        Func<TResult> onLastRefreshTimestamp,
        Func<TResult> onCurrentPerformanceRisk,
        Func<TResult> onRecommendationOptionsSavingsOpportunityPercentage,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsCurrency,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsValue,
        Func<TResult> onTags,
        Func<TResult> onEffectiveRecommendationPreferencesSavingsEstimationMode,
        Func<TResult> onRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountId => onAccountId(),
            _ when this == FunctionArn => onFunctionArn(),
            _ when this == FunctionVersion => onFunctionVersion(),
            _ when this == Finding => onFinding(),
            _ when this == FindingReasonCodes => onFindingReasonCodes(),
            _ when this == NumberOfInvocations => onNumberOfInvocations(),
            _ when this == UtilizationMetricsDurationMaximum => onUtilizationMetricsDurationMaximum(),
            _ when this == UtilizationMetricsDurationAverage => onUtilizationMetricsDurationAverage(),
            _ when this == UtilizationMetricsMemoryMaximum => onUtilizationMetricsMemoryMaximum(),
            _ when this == UtilizationMetricsMemoryAverage => onUtilizationMetricsMemoryAverage(),
            _ when this == LookbackPeriodInDays => onLookbackPeriodInDays(),
            _ when this == CurrentConfigurationMemorySize => onCurrentConfigurationMemorySize(),
            _ when this == CurrentConfigurationTimeout => onCurrentConfigurationTimeout(),
            _ when this == CurrentCostTotal => onCurrentCostTotal(),
            _ when this == CurrentCostAverage => onCurrentCostAverage(),
            _ when this ==
                RecommendationOptionsConfigurationMemorySize => onRecommendationOptionsConfigurationMemorySize(),
            _ when this == RecommendationOptionsCostLow => onRecommendationOptionsCostLow(),
            _ when this == RecommendationOptionsCostHigh => onRecommendationOptionsCostHigh(),
            _ when this ==
                RecommendationOptionsProjectedUtilizationMetricsDurationLowerBound => onRecommendationOptionsProjectedUtilizationMetricsDurationLowerBound(),
            _ when this ==
                RecommendationOptionsProjectedUtilizationMetricsDurationUpperBound => onRecommendationOptionsProjectedUtilizationMetricsDurationUpperBound(),
            _ when this ==
                RecommendationOptionsProjectedUtilizationMetricsDurationExpected => onRecommendationOptionsProjectedUtilizationMetricsDurationExpected(),
            _ when this == LastRefreshTimestamp => onLastRefreshTimestamp(),
            _ when this == CurrentPerformanceRisk => onCurrentPerformanceRisk(),
            _ when this ==
                RecommendationOptionsSavingsOpportunityPercentage => onRecommendationOptionsSavingsOpportunityPercentage(),
            _ when this ==
                RecommendationOptionsEstimatedMonthlySavingsCurrency => onRecommendationOptionsEstimatedMonthlySavingsCurrency(),
            _ when this ==
                RecommendationOptionsEstimatedMonthlySavingsValue => onRecommendationOptionsEstimatedMonthlySavingsValue(),
            _ when this == Tags => onTags(),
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
        Action onFunctionArn,
        Action onFunctionVersion,
        Action onFinding,
        Action onFindingReasonCodes,
        Action onNumberOfInvocations,
        Action onUtilizationMetricsDurationMaximum,
        Action onUtilizationMetricsDurationAverage,
        Action onUtilizationMetricsMemoryMaximum,
        Action onUtilizationMetricsMemoryAverage,
        Action onLookbackPeriodInDays,
        Action onCurrentConfigurationMemorySize,
        Action onCurrentConfigurationTimeout,
        Action onCurrentCostTotal,
        Action onCurrentCostAverage,
        Action onRecommendationOptionsConfigurationMemorySize,
        Action onRecommendationOptionsCostLow,
        Action onRecommendationOptionsCostHigh,
        Action onRecommendationOptionsProjectedUtilizationMetricsDurationLowerBound,
        Action onRecommendationOptionsProjectedUtilizationMetricsDurationUpperBound,
        Action onRecommendationOptionsProjectedUtilizationMetricsDurationExpected,
        Action onLastRefreshTimestamp,
        Action onCurrentPerformanceRisk,
        Action onRecommendationOptionsSavingsOpportunityPercentage,
        Action onRecommendationOptionsEstimatedMonthlySavingsCurrency,
        Action onRecommendationOptionsEstimatedMonthlySavingsValue,
        Action onTags,
        Action onEffectiveRecommendationPreferencesSavingsEstimationMode,
        Action onRecommendationOptionsSavingsOpportunityAfterDiscountsPercentage,
        Action onRecommendationOptionsEstimatedMonthlySavingsCurrencyAfterDiscounts,
        Action onRecommendationOptionsEstimatedMonthlySavingsValueAfterDiscounts,
        Action<string> otherwise)
    {
        if (this == AccountId) onAccountId();
        else if (this == FunctionArn) onFunctionArn();
        else if (this == FunctionVersion) onFunctionVersion();
        else if (this == Finding) onFinding();
        else if (this == FindingReasonCodes) onFindingReasonCodes();
        else if (this == NumberOfInvocations) onNumberOfInvocations();
        else if (this == UtilizationMetricsDurationMaximum) onUtilizationMetricsDurationMaximum();
        else if (this == UtilizationMetricsDurationAverage) onUtilizationMetricsDurationAverage();
        else if (this == UtilizationMetricsMemoryMaximum) onUtilizationMetricsMemoryMaximum();
        else if (this == UtilizationMetricsMemoryAverage) onUtilizationMetricsMemoryAverage();
        else if (this == LookbackPeriodInDays) onLookbackPeriodInDays();
        else if (this == CurrentConfigurationMemorySize) onCurrentConfigurationMemorySize();
        else if (this == CurrentConfigurationTimeout) onCurrentConfigurationTimeout();
        else if (this == CurrentCostTotal) onCurrentCostTotal();
        else if (this == CurrentCostAverage) onCurrentCostAverage();
        else if (this == RecommendationOptionsConfigurationMemorySize) onRecommendationOptionsConfigurationMemorySize();
        else if (this == RecommendationOptionsCostLow) onRecommendationOptionsCostLow();
        else if (this == RecommendationOptionsCostHigh) onRecommendationOptionsCostHigh();
        else if (this ==
            RecommendationOptionsProjectedUtilizationMetricsDurationLowerBound) onRecommendationOptionsProjectedUtilizationMetricsDurationLowerBound();
        else if (this ==
            RecommendationOptionsProjectedUtilizationMetricsDurationUpperBound) onRecommendationOptionsProjectedUtilizationMetricsDurationUpperBound();
        else if (this ==
            RecommendationOptionsProjectedUtilizationMetricsDurationExpected) onRecommendationOptionsProjectedUtilizationMetricsDurationExpected();
        else if (this == LastRefreshTimestamp) onLastRefreshTimestamp();
        else if (this == CurrentPerformanceRisk) onCurrentPerformanceRisk();
        else if (this ==
            RecommendationOptionsSavingsOpportunityPercentage) onRecommendationOptionsSavingsOpportunityPercentage();
        else if (this ==
            RecommendationOptionsEstimatedMonthlySavingsCurrency) onRecommendationOptionsEstimatedMonthlySavingsCurrency();
        else if (this ==
            RecommendationOptionsEstimatedMonthlySavingsValue) onRecommendationOptionsEstimatedMonthlySavingsValue();
        else if (this == Tags) onTags();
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
