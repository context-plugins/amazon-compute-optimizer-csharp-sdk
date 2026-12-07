using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// Describes the savings estimation mode used for calculating savings opportunity. Only the account manager or delegated administrator of your organization can activate this preference.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SavingsEstimationModeAwsComputeOptimizerAwsComputeOptimizerApi>))]
public sealed class SavingsEstimationModeAwsComputeOptimizerAwsComputeOptimizerApi : OpenStringEnum<SavingsEstimationModeAwsComputeOptimizerAwsComputeOptimizerApi>
{
    private SavingsEstimationModeAwsComputeOptimizerAwsComputeOptimizerApi(string value) : base(value)
    {
    }

    public static readonly SavingsEstimationModeAwsComputeOptimizerAwsComputeOptimizerApi AfterDiscounts = new(
        "AfterDiscounts");

    public static readonly SavingsEstimationModeAwsComputeOptimizerAwsComputeOptimizerApi BeforeDiscounts = new(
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
