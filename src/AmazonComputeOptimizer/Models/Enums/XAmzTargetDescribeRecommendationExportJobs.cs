using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeRecommendationExportJobs>))]
public sealed class XAmzTargetDescribeRecommendationExportJobs : OpenStringEnum<XAmzTargetDescribeRecommendationExportJobs>
{
    private XAmzTargetDescribeRecommendationExportJobs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeRecommendationExportJobs ComputeOptimizerServiceDescribeRecommendationExportJobs = new(
        "ComputeOptimizerService.DescribeRecommendationExportJobs");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceDescribeRecommendationExportJobs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceDescribeRecommendationExportJobs => onComputeOptimizerServiceDescribeRecommendationExportJobs(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceDescribeRecommendationExportJobs, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceDescribeRecommendationExportJobs) onComputeOptimizerServiceDescribeRecommendationExportJobs();
        else otherwise(Value);
    }
}
