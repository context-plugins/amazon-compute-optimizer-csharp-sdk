using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The risk of the current Lambda function not meeting the performance needs of its workloads. The higher the risk, the more likely the current Lambda function requires more memory.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CurrentPerformanceRiskLambdaFunctionRecommendation>))]
public sealed class CurrentPerformanceRiskLambdaFunctionRecommendation : OpenStringEnum<CurrentPerformanceRiskLambdaFunctionRecommendation>
{
    private CurrentPerformanceRiskLambdaFunctionRecommendation(string value) : base(value)
    {
    }

    public static readonly CurrentPerformanceRiskLambdaFunctionRecommendation VeryLow = new("VeryLow");

    public static readonly CurrentPerformanceRiskLambdaFunctionRecommendation Low = new("Low");

    public static readonly CurrentPerformanceRiskLambdaFunctionRecommendation Medium = new("Medium");

    public static readonly CurrentPerformanceRiskLambdaFunctionRecommendation High = new("High");

    public TResult Match<TResult>(Func<TResult> onVeryLow,
        Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VeryLow => onVeryLow(),
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onVeryLow, Action onLow, Action onMedium, Action onHigh, Action<string> otherwise)
    {
        if (this == VeryLow) onVeryLow();
        else if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
