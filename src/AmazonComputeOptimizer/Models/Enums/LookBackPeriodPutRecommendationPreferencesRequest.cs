using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The preference to control the number of days the utilization metrics of the Amazon Web Services resource are analyzed. When this preference isn't specified, we use the default value DAYS_14. You can only set this preference for the Amazon EC2 instance, Auto Scaling group, Amazon EBS volume, Amazon ECS service on Fargate, Amazon RDS DB instance, and Aurora DB cluster storage resource types. Lookback period preferences for Amazon EC2 instances, Amazon EBS volumes, Amazon ECS services, Amazon RDS DB instances, and Aurora DB cluster storage resource types can be set at the organization, account, a
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LookBackPeriodPutRecommendationPreferencesRequest>))]
public sealed class LookBackPeriodPutRecommendationPreferencesRequest : OpenStringEnum<LookBackPeriodPutRecommendationPreferencesRequest>
{
    private LookBackPeriodPutRecommendationPreferencesRequest(string value) : base(value)
    {
    }

    public static readonly LookBackPeriodPutRecommendationPreferencesRequest Days14 = new("DAYS_14");

    public static readonly LookBackPeriodPutRecommendationPreferencesRequest Days32 = new("DAYS_32");

    public static readonly LookBackPeriodPutRecommendationPreferencesRequest Days93 = new("DAYS_93");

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
