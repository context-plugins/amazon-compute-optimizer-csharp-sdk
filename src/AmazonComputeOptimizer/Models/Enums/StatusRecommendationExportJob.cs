using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The status of the export job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusRecommendationExportJob>))]
public sealed class StatusRecommendationExportJob : OpenStringEnum<StatusRecommendationExportJob>
{
    private StatusRecommendationExportJob(string value) : base(value)
    {
    }

    public static readonly StatusRecommendationExportJob Queued = new("Queued");

    public static readonly StatusRecommendationExportJob InProgress = new("InProgress");

    public static readonly StatusRecommendationExportJob Complete = new("Complete");

    public static readonly StatusRecommendationExportJob Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onInProgress,
        Func<TResult> onComplete,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == InProgress => onInProgress(),
            _ when this == Complete => onComplete(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued,
        Action onInProgress,
        Action onComplete,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == InProgress) onInProgress();
        else if (this == Complete) onComplete();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
