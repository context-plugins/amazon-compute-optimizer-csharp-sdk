using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The finding classification for an instance that runs on a license. Findings include: InsufficentMetrics — When Compute Optimizer detects that your CloudWatch Application Insights isn't enabled or is enabled with insufficient permissions. NotOptimized — When Compute Optimizer detects that your EC2 infrastructure isn't using any of the SQL server license features you're paying for, a license is considered not optimized. Optimized — When Compute Optimizer detects that all specifications of your license meet the performance requirements of your workload.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FindingLicenseRecommendation>))]
public sealed class FindingLicenseRecommendation : OpenStringEnum<FindingLicenseRecommendation>
{
    private FindingLicenseRecommendation(string value) : base(value)
    {
    }

    public static readonly FindingLicenseRecommendation InsufficientMetrics = new("InsufficientMetrics");

    public static readonly FindingLicenseRecommendation Optimized = new("Optimized");

    public static readonly FindingLicenseRecommendation NotOptimized = new("NotOptimized");

    public TResult Match<TResult>(Func<TResult> onInsufficientMetrics,
        Func<TResult> onOptimized,
        Func<TResult> onNotOptimized,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InsufficientMetrics => onInsufficientMetrics(),
            _ when this == Optimized => onOptimized(),
            _ when this == NotOptimized => onNotOptimized(),
            _ => otherwise(Value)
        };

    public void Match(Action onInsufficientMetrics, Action onOptimized, Action onNotOptimized, Action<string> otherwise)
    {
        if (this == InsufficientMetrics) onInsufficientMetrics();
        else if (this == Optimized) onOptimized();
        else if (this == NotOptimized) onNotOptimized();
        else otherwise(Value);
    }
}
