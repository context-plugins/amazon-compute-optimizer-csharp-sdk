using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetEbsVolumeRecommendations>))]
public sealed class XAmzTargetGetEbsVolumeRecommendations : OpenStringEnum<XAmzTargetGetEbsVolumeRecommendations>
{
    private XAmzTargetGetEbsVolumeRecommendations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetEbsVolumeRecommendations ComputeOptimizerServiceGetEbsVolumeRecommendations = new(
        "ComputeOptimizerService.GetEBSVolumeRecommendations");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceGetEbsVolumeRecommendations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceGetEbsVolumeRecommendations => onComputeOptimizerServiceGetEbsVolumeRecommendations(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceGetEbsVolumeRecommendations, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceGetEbsVolumeRecommendations) onComputeOptimizerServiceGetEbsVolumeRecommendations();
        else otherwise(Value);
    }
}
