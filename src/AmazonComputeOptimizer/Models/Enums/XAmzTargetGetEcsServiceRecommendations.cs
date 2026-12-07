using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetEcsServiceRecommendations>))]
public sealed class XAmzTargetGetEcsServiceRecommendations : OpenStringEnum<XAmzTargetGetEcsServiceRecommendations>
{
    private XAmzTargetGetEcsServiceRecommendations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetEcsServiceRecommendations ComputeOptimizerServiceGetEcsServiceRecommendations = new(
        "ComputeOptimizerService.GetECSServiceRecommendations");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceGetEcsServiceRecommendations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceGetEcsServiceRecommendations => onComputeOptimizerServiceGetEcsServiceRecommendations(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceGetEcsServiceRecommendations, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceGetEcsServiceRecommendations) onComputeOptimizerServiceGetEcsServiceRecommendations();
        else otherwise(Value);
    }
}
