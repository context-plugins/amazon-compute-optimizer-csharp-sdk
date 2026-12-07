using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The status of the inferred workload types recommendation preference to create or update. The inferred workload type feature is active by default. To deactivate it, create a recommendation preference. Specify the Inactive status to deactivate the feature, or specify Active to activate it. For more information, see Inferred workload types in the Compute Optimizer User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InferredWorkloadTypesPutRecommendationPreferencesRequest>))]
public sealed class InferredWorkloadTypesPutRecommendationPreferencesRequest : OpenStringEnum<InferredWorkloadTypesPutRecommendationPreferencesRequest>
{
    private InferredWorkloadTypesPutRecommendationPreferencesRequest(string value) : base(value)
    {
    }

    public static readonly InferredWorkloadTypesPutRecommendationPreferencesRequest Active = new("Active");

    public static readonly InferredWorkloadTypesPutRecommendationPreferencesRequest Inactive = new("Inactive");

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
