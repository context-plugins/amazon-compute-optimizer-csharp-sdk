using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the metric source provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Provider>))]
public sealed class Provider : OpenStringEnum<Provider>
{
    private Provider(string value) : base(value)
    {
    }

    public static readonly Provider CloudWatchApplicationInsights = new("CloudWatchApplicationInsights");

    public TResult Match<TResult>(Func<TResult> onCloudWatchApplicationInsights, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudWatchApplicationInsights => onCloudWatchApplicationInsights(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudWatchApplicationInsights, Action<string> otherwise)
    {
        if (this == CloudWatchApplicationInsights) onCloudWatchApplicationInsights();
        else otherwise(Value);
    }
}
