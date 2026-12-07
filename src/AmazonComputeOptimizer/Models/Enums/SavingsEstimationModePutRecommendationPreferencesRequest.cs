using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The status of the savings estimation mode preference to create or update. Specify the AfterDiscounts status to activate the preference, or specify BeforeDiscounts to deactivate the preference. Only the account manager or delegated administrator of your organization can activate this preference. For more information, see Savings estimation mode in the Compute Optimizer User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SavingsEstimationModePutRecommendationPreferencesRequest>))]
public sealed class SavingsEstimationModePutRecommendationPreferencesRequest : OpenStringEnum<SavingsEstimationModePutRecommendationPreferencesRequest>
{
    private SavingsEstimationModePutRecommendationPreferencesRequest(string value) : base(value)
    {
    }

    public static readonly SavingsEstimationModePutRecommendationPreferencesRequest AfterDiscounts = new(
        "AfterDiscounts");

    public static readonly SavingsEstimationModePutRecommendationPreferencesRequest BeforeDiscounts = new(
        "BeforeDiscounts");

    public TResult Match<TResult>(Func<TResult> onAfterDiscounts,
        Func<TResult> onBeforeDiscounts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AfterDiscounts => onAfterDiscounts(),
            _ when this == BeforeDiscounts => onBeforeDiscounts(),
            _ => otherwise(Value)
        };

    public void Match(Action onAfterDiscounts, Action onBeforeDiscounts, Action<string> otherwise)
    {
        if (this == AfterDiscounts) onAfterDiscounts();
        else if (this == BeforeDiscounts) onBeforeDiscounts();
        else otherwise(Value);
    }
}
