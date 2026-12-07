using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The status of the enhanced infrastructure metrics recommendation preference. Considers all applicable preferences that you might have set at the resource, account, and organization level. A status of Active confirms that the preference is applied in the latest recommendation refresh, and a status of Inactive confirms that it's not yet applied to recommendations. To validate whether the preference is applied to your last generated set of recommendations, review the effectiveRecommendationPreferences value in the response of the GetAutoScalingGroupRecommendations and GetEC2InstanceRecommendation
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EnhancedInfrastructureMetricsGetEffectiveRecommendationPreferencesResponse>))]
public sealed class EnhancedInfrastructureMetricsGetEffectiveRecommendationPreferencesResponse : OpenStringEnum<EnhancedInfrastructureMetricsGetEffectiveRecommendationPreferencesResponse>
{
    private EnhancedInfrastructureMetricsGetEffectiveRecommendationPreferencesResponse(string value) : base(value)
    {
    }

    public static readonly EnhancedInfrastructureMetricsGetEffectiveRecommendationPreferencesResponse Active = new(
        "Active");

    public static readonly EnhancedInfrastructureMetricsGetEffectiveRecommendationPreferencesResponse Inactive = new(
        "Inactive");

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
