using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetExportEbsVolumeRecommendations>))]
public sealed class XAmzTargetExportEbsVolumeRecommendations : OpenStringEnum<XAmzTargetExportEbsVolumeRecommendations>
{
    private XAmzTargetExportEbsVolumeRecommendations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetExportEbsVolumeRecommendations ComputeOptimizerServiceExportEbsVolumeRecommendations = new(
        "ComputeOptimizerService.ExportEBSVolumeRecommendations");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceExportEbsVolumeRecommendations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceExportEbsVolumeRecommendations => onComputeOptimizerServiceExportEbsVolumeRecommendations(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceExportEbsVolumeRecommendations, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceExportEbsVolumeRecommendations) onComputeOptimizerServiceExportEbsVolumeRecommendations();
        else otherwise(Value);
    }
}
