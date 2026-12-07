using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetEc2InstanceRecommendations>))]
public sealed class XAmzTargetGetEc2InstanceRecommendations : OpenStringEnum<XAmzTargetGetEc2InstanceRecommendations>
{
    private XAmzTargetGetEc2InstanceRecommendations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetEc2InstanceRecommendations ComputeOptimizerServiceGetEc2InstanceRecommendations = new(
        "ComputeOptimizerService.GetEC2InstanceRecommendations");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceGetEc2InstanceRecommendations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceGetEc2InstanceRecommendations => onComputeOptimizerServiceGetEc2InstanceRecommendations(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceGetEc2InstanceRecommendations, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceGetEc2InstanceRecommendations) onComputeOptimizerServiceGetEc2InstanceRecommendations();
        else otherwise(Value);
    }
}
