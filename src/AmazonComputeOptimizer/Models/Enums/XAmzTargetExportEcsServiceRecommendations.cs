using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetExportEcsServiceRecommendations>))]
public sealed class XAmzTargetExportEcsServiceRecommendations : OpenStringEnum<XAmzTargetExportEcsServiceRecommendations>
{
    private XAmzTargetExportEcsServiceRecommendations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetExportEcsServiceRecommendations ComputeOptimizerServiceExportEcsServiceRecommendations = new(
        "ComputeOptimizerService.ExportECSServiceRecommendations");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceExportEcsServiceRecommendations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceExportEcsServiceRecommendations => onComputeOptimizerServiceExportEcsServiceRecommendations(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceExportEcsServiceRecommendations, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceExportEcsServiceRecommendations) onComputeOptimizerServiceExportEcsServiceRecommendations();
        else otherwise(Value);
    }
}
