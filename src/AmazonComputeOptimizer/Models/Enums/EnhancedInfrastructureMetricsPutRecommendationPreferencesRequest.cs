using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The status of the enhanced infrastructure metrics recommendation preference to create or update. Specify the Active status to activate the preference, or specify Inactive to deactivate the preference. For more information, see Enhanced infrastructure metrics in the Compute Optimizer User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EnhancedInfrastructureMetricsPutRecommendationPreferencesRequest>))]
public sealed class EnhancedInfrastructureMetricsPutRecommendationPreferencesRequest : OpenStringEnum<EnhancedInfrastructureMetricsPutRecommendationPreferencesRequest>
{
    private EnhancedInfrastructureMetricsPutRecommendationPreferencesRequest(string value) : base(value)
    {
    }

    public static readonly EnhancedInfrastructureMetricsPutRecommendationPreferencesRequest Active = new("Active");

    public static readonly EnhancedInfrastructureMetricsPutRecommendationPreferencesRequest Inactive = new("Inactive");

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
