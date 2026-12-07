using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The number of days for which utilization metrics were analyzed for the volume.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LookBackPeriodEbsEffectiveRecommendationPreferences>))]
public sealed class LookBackPeriodEbsEffectiveRecommendationPreferences : OpenStringEnum<LookBackPeriodEbsEffectiveRecommendationPreferences>
{
    private LookBackPeriodEbsEffectiveRecommendationPreferences(string value) : base(value)
    {
    }

    public static readonly LookBackPeriodEbsEffectiveRecommendationPreferences Days14 = new("DAYS_14");

    public static readonly LookBackPeriodEbsEffectiveRecommendationPreferences Days32 = new("DAYS_32");

    public static readonly LookBackPeriodEbsEffectiveRecommendationPreferences Days93 = new("DAYS_93");

    public TResult Match<TResult>(Func<TResult> onDays14,
        Func<TResult> onDays32,
        Func<TResult> onDays93,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Days14 => onDays14(),
            _ when this == Days32 => onDays32(),
            _ when this == Days93 => onDays93(),
            _ => otherwise(Value)
        };

    public void Match(Action onDays14, Action onDays32, Action onDays93, Action<string> otherwise)
    {
        if (this == Days14) onDays14();
        else if (this == Days32) onDays32();
        else if (this == Days93) onDays93();
        else otherwise(Value);
    }
}
