using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FindingReasonCodeAwsComputeOptimizerOperationsApi>))]
public sealed class FindingReasonCodeAwsComputeOptimizerOperationsApi : OpenStringEnum<FindingReasonCodeAwsComputeOptimizerOperationsApi>
{
    private FindingReasonCodeAwsComputeOptimizerOperationsApi(string value) : base(value)
    {
    }

    public static readonly FindingReasonCodeAwsComputeOptimizerOperationsApi InvalidCloudWatchApplicationInsightsSetup = new(
        "InvalidCloudWatchApplicationInsightsSetup");

    public static readonly FindingReasonCodeAwsComputeOptimizerOperationsApi CloudWatchApplicationInsightsError = new(
        "CloudWatchApplicationInsightsError");

    public static readonly FindingReasonCodeAwsComputeOptimizerOperationsApi LicenseOverprovisioned = new(
        "LicenseOverprovisioned");

    public static readonly FindingReasonCodeAwsComputeOptimizerOperationsApi Optimized = new("Optimized");

    public TResult Match<TResult>(Func<TResult> onInvalidCloudWatchApplicationInsightsSetup,
        Func<TResult> onCloudWatchApplicationInsightsError,
        Func<TResult> onLicenseOverprovisioned,
        Func<TResult> onOptimized,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InvalidCloudWatchApplicationInsightsSetup => onInvalidCloudWatchApplicationInsightsSetup(),
            _ when this == CloudWatchApplicationInsightsError => onCloudWatchApplicationInsightsError(),
            _ when this == LicenseOverprovisioned => onLicenseOverprovisioned(),
            _ when this == Optimized => onOptimized(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvalidCloudWatchApplicationInsightsSetup,
        Action onCloudWatchApplicationInsightsError,
        Action onLicenseOverprovisioned,
        Action onOptimized,
        Action<string> otherwise)
    {
        if (this == InvalidCloudWatchApplicationInsightsSetup) onInvalidCloudWatchApplicationInsightsSetup();
        else if (this == CloudWatchApplicationInsightsError) onCloudWatchApplicationInsightsError();
        else if (this == LicenseOverprovisioned) onLicenseOverprovisioned();
        else if (this == Optimized) onOptimized();
        else otherwise(Value);
    }
}
