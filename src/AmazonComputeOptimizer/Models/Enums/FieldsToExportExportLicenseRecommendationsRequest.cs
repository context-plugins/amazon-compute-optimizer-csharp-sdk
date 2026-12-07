using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FieldsToExportExportLicenseRecommendationsRequest>))]
public sealed class FieldsToExportExportLicenseRecommendationsRequest : OpenStringEnum<FieldsToExportExportLicenseRecommendationsRequest>
{
    private FieldsToExportExportLicenseRecommendationsRequest(string value) : base(value)
    {
    }

    public static readonly FieldsToExportExportLicenseRecommendationsRequest AccountId = new("AccountId");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest ResourceArn = new("ResourceArn");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest LookbackPeriodInDays = new(
        "LookbackPeriodInDays");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest LastRefreshTimestamp = new(
        "LastRefreshTimestamp");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest Finding = new("Finding");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest FindingReasonCodes = new(
        "FindingReasonCodes");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest CurrentLicenseConfigurationNumberOfCores = new(
        "CurrentLicenseConfigurationNumberOfCores");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest CurrentLicenseConfigurationInstanceType = new(
        "CurrentLicenseConfigurationInstanceType");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest CurrentLicenseConfigurationOperatingSystem = new(
        "CurrentLicenseConfigurationOperatingSystem");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest CurrentLicenseConfigurationLicenseName = new(
        "CurrentLicenseConfigurationLicenseName");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest CurrentLicenseConfigurationLicenseEdition = new(
        "CurrentLicenseConfigurationLicenseEdition");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest CurrentLicenseConfigurationLicenseModel = new(
        "CurrentLicenseConfigurationLicenseModel");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest CurrentLicenseConfigurationLicenseVersion = new(
        "CurrentLicenseConfigurationLicenseVersion");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest CurrentLicenseConfigurationMetricsSource = new(
        "CurrentLicenseConfigurationMetricsSource");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest RecommendationOptionsOperatingSystem = new(
        "RecommendationOptionsOperatingSystem");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest RecommendationOptionsLicenseEdition = new(
        "RecommendationOptionsLicenseEdition");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest RecommendationOptionsLicenseModel = new(
        "RecommendationOptionsLicenseModel");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest RecommendationOptionsSavingsOpportunityPercentage = new(
        "RecommendationOptionsSavingsOpportunityPercentage");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest RecommendationOptionsEstimatedMonthlySavingsCurrency = new(
        "RecommendationOptionsEstimatedMonthlySavingsCurrency");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest RecommendationOptionsEstimatedMonthlySavingsValue = new(
        "RecommendationOptionsEstimatedMonthlySavingsValue");

    public static readonly FieldsToExportExportLicenseRecommendationsRequest Tags = new("Tags");

    public TResult Match<TResult>(Func<TResult> onAccountId,
        Func<TResult> onResourceArn,
        Func<TResult> onLookbackPeriodInDays,
        Func<TResult> onLastRefreshTimestamp,
        Func<TResult> onFinding,
        Func<TResult> onFindingReasonCodes,
        Func<TResult> onCurrentLicenseConfigurationNumberOfCores,
        Func<TResult> onCurrentLicenseConfigurationInstanceType,
        Func<TResult> onCurrentLicenseConfigurationOperatingSystem,
        Func<TResult> onCurrentLicenseConfigurationLicenseName,
        Func<TResult> onCurrentLicenseConfigurationLicenseEdition,
        Func<TResult> onCurrentLicenseConfigurationLicenseModel,
        Func<TResult> onCurrentLicenseConfigurationLicenseVersion,
        Func<TResult> onCurrentLicenseConfigurationMetricsSource,
        Func<TResult> onRecommendationOptionsOperatingSystem,
        Func<TResult> onRecommendationOptionsLicenseEdition,
        Func<TResult> onRecommendationOptionsLicenseModel,
        Func<TResult> onRecommendationOptionsSavingsOpportunityPercentage,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsCurrency,
        Func<TResult> onRecommendationOptionsEstimatedMonthlySavingsValue,
        Func<TResult> onTags,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountId => onAccountId(),
            _ when this == ResourceArn => onResourceArn(),
            _ when this == LookbackPeriodInDays => onLookbackPeriodInDays(),
            _ when this == LastRefreshTimestamp => onLastRefreshTimestamp(),
            _ when this == Finding => onFinding(),
            _ when this == FindingReasonCodes => onFindingReasonCodes(),
            _ when this == CurrentLicenseConfigurationNumberOfCores => onCurrentLicenseConfigurationNumberOfCores(),
            _ when this == CurrentLicenseConfigurationInstanceType => onCurrentLicenseConfigurationInstanceType(),
            _ when this == CurrentLicenseConfigurationOperatingSystem => onCurrentLicenseConfigurationOperatingSystem(),
            _ when this == CurrentLicenseConfigurationLicenseName => onCurrentLicenseConfigurationLicenseName(),
            _ when this == CurrentLicenseConfigurationLicenseEdition => onCurrentLicenseConfigurationLicenseEdition(),
            _ when this == CurrentLicenseConfigurationLicenseModel => onCurrentLicenseConfigurationLicenseModel(),
            _ when this == CurrentLicenseConfigurationLicenseVersion => onCurrentLicenseConfigurationLicenseVersion(),
            _ when this == CurrentLicenseConfigurationMetricsSource => onCurrentLicenseConfigurationMetricsSource(),
            _ when this == RecommendationOptionsOperatingSystem => onRecommendationOptionsOperatingSystem(),
            _ when this == RecommendationOptionsLicenseEdition => onRecommendationOptionsLicenseEdition(),
            _ when this == RecommendationOptionsLicenseModel => onRecommendationOptionsLicenseModel(),
            _ when this ==
                RecommendationOptionsSavingsOpportunityPercentage => onRecommendationOptionsSavingsOpportunityPercentage(),
            _ when this ==
                RecommendationOptionsEstimatedMonthlySavingsCurrency => onRecommendationOptionsEstimatedMonthlySavingsCurrency(),
            _ when this ==
                RecommendationOptionsEstimatedMonthlySavingsValue => onRecommendationOptionsEstimatedMonthlySavingsValue(),
            _ when this == Tags => onTags(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccountId,
        Action onResourceArn,
        Action onLookbackPeriodInDays,
        Action onLastRefreshTimestamp,
        Action onFinding,
        Action onFindingReasonCodes,
        Action onCurrentLicenseConfigurationNumberOfCores,
        Action onCurrentLicenseConfigurationInstanceType,
        Action onCurrentLicenseConfigurationOperatingSystem,
        Action onCurrentLicenseConfigurationLicenseName,
        Action onCurrentLicenseConfigurationLicenseEdition,
        Action onCurrentLicenseConfigurationLicenseModel,
        Action onCurrentLicenseConfigurationLicenseVersion,
        Action onCurrentLicenseConfigurationMetricsSource,
        Action onRecommendationOptionsOperatingSystem,
        Action onRecommendationOptionsLicenseEdition,
        Action onRecommendationOptionsLicenseModel,
        Action onRecommendationOptionsSavingsOpportunityPercentage,
        Action onRecommendationOptionsEstimatedMonthlySavingsCurrency,
        Action onRecommendationOptionsEstimatedMonthlySavingsValue,
        Action onTags,
        Action<string> otherwise)
    {
        if (this == AccountId) onAccountId();
        else if (this == ResourceArn) onResourceArn();
        else if (this == LookbackPeriodInDays) onLookbackPeriodInDays();
        else if (this == LastRefreshTimestamp) onLastRefreshTimestamp();
        else if (this == Finding) onFinding();
        else if (this == FindingReasonCodes) onFindingReasonCodes();
        else if (this == CurrentLicenseConfigurationNumberOfCores) onCurrentLicenseConfigurationNumberOfCores();
        else if (this == CurrentLicenseConfigurationInstanceType) onCurrentLicenseConfigurationInstanceType();
        else if (this == CurrentLicenseConfigurationOperatingSystem) onCurrentLicenseConfigurationOperatingSystem();
        else if (this == CurrentLicenseConfigurationLicenseName) onCurrentLicenseConfigurationLicenseName();
        else if (this == CurrentLicenseConfigurationLicenseEdition) onCurrentLicenseConfigurationLicenseEdition();
        else if (this == CurrentLicenseConfigurationLicenseModel) onCurrentLicenseConfigurationLicenseModel();
        else if (this == CurrentLicenseConfigurationLicenseVersion) onCurrentLicenseConfigurationLicenseVersion();
        else if (this == CurrentLicenseConfigurationMetricsSource) onCurrentLicenseConfigurationMetricsSource();
        else if (this == RecommendationOptionsOperatingSystem) onRecommendationOptionsOperatingSystem();
        else if (this == RecommendationOptionsLicenseEdition) onRecommendationOptionsLicenseEdition();
        else if (this == RecommendationOptionsLicenseModel) onRecommendationOptionsLicenseModel();
        else if (this ==
            RecommendationOptionsSavingsOpportunityPercentage) onRecommendationOptionsSavingsOpportunityPercentage();
        else if (this ==
            RecommendationOptionsEstimatedMonthlySavingsCurrency) onRecommendationOptionsEstimatedMonthlySavingsCurrency();
        else if (this ==
            RecommendationOptionsEstimatedMonthlySavingsValue) onRecommendationOptionsEstimatedMonthlySavingsValue();
        else if (this == Tags) onTags();
        else otherwise(Value);
    }
}
