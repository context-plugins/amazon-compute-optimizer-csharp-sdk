using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetExportIdleRecommendations>))]
public sealed class XAmzTargetExportIdleRecommendations : OpenStringEnum<XAmzTargetExportIdleRecommendations>
{
    private XAmzTargetExportIdleRecommendations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetExportIdleRecommendations ComputeOptimizerServiceExportIdleRecommendations = new(
        "ComputeOptimizerService.ExportIdleRecommendations");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceExportIdleRecommendations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceExportIdleRecommendations => onComputeOptimizerServiceExportIdleRecommendations(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceExportIdleRecommendations, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceExportIdleRecommendations) onComputeOptimizerServiceExportIdleRecommendations();
        else otherwise(Value);
    }
}
