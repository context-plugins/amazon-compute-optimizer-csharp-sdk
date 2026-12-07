using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RecommendationPreferenceName>))]
public sealed class RecommendationPreferenceName : OpenStringEnum<RecommendationPreferenceName>
{
    private RecommendationPreferenceName(string value) : base(value)
    {
    }

    public static readonly RecommendationPreferenceName EnhancedInfrastructureMetrics = new(
        "EnhancedInfrastructureMetrics");

    public static readonly RecommendationPreferenceName InferredWorkloadTypes = new("InferredWorkloadTypes");

    public static readonly RecommendationPreferenceName ExternalMetricsPreference = new("ExternalMetricsPreference");

    public static readonly RecommendationPreferenceName LookBackPeriodPreference = new("LookBackPeriodPreference");

    public static readonly RecommendationPreferenceName PreferredResources = new("PreferredResources");

    public static readonly RecommendationPreferenceName UtilizationPreferences = new("UtilizationPreferences");

    public TResult Match<TResult>(Func<TResult> onEnhancedInfrastructureMetrics,
        Func<TResult> onInferredWorkloadTypes,
        Func<TResult> onExternalMetricsPreference,
        Func<TResult> onLookBackPeriodPreference,
        Func<TResult> onPreferredResources,
        Func<TResult> onUtilizationPreferences,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EnhancedInfrastructureMetrics => onEnhancedInfrastructureMetrics(),
            _ when this == InferredWorkloadTypes => onInferredWorkloadTypes(),
            _ when this == ExternalMetricsPreference => onExternalMetricsPreference(),
            _ when this == LookBackPeriodPreference => onLookBackPeriodPreference(),
            _ when this == PreferredResources => onPreferredResources(),
            _ when this == UtilizationPreferences => onUtilizationPreferences(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnhancedInfrastructureMetrics,
        Action onInferredWorkloadTypes,
        Action onExternalMetricsPreference,
        Action onLookBackPeriodPreference,
        Action onPreferredResources,
        Action onUtilizationPreferences,
        Action<string> otherwise)
    {
        if (this == EnhancedInfrastructureMetrics) onEnhancedInfrastructureMetrics();
        else if (this == InferredWorkloadTypes) onInferredWorkloadTypes();
        else if (this == ExternalMetricsPreference) onExternalMetricsPreference();
        else if (this == LookBackPeriodPreference) onLookBackPeriodPreference();
        else if (this == PreferredResources) onPreferredResources();
        else if (this == UtilizationPreferences) onUtilizationPreferences();
        else otherwise(Value);
    }
}
