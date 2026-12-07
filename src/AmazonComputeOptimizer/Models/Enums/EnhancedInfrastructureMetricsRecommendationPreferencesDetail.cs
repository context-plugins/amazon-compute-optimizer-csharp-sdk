using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The status of the enhanced infrastructure metrics recommendation preference. When the recommendations page is refreshed, a status of Active confirms that the preference is applied to the recommendations, and a status of Inactive confirms that the preference isn't yet applied to recommendations. For more information, see Enhanced infrastructure metrics in the Compute Optimizer User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EnhancedInfrastructureMetricsRecommendationPreferencesDetail>))]
public sealed class EnhancedInfrastructureMetricsRecommendationPreferencesDetail : OpenStringEnum<EnhancedInfrastructureMetricsRecommendationPreferencesDetail>
{
    private EnhancedInfrastructureMetricsRecommendationPreferencesDetail(string value) : base(value)
    {
    }

    public static readonly EnhancedInfrastructureMetricsRecommendationPreferencesDetail Active = new("Active");

    public static readonly EnhancedInfrastructureMetricsRecommendationPreferencesDetail Inactive = new("Inactive");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
