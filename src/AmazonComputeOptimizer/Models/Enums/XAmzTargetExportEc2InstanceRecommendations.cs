using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetExportEc2InstanceRecommendations>))]
public sealed class XAmzTargetExportEc2InstanceRecommendations : OpenStringEnum<XAmzTargetExportEc2InstanceRecommendations>
{
    private XAmzTargetExportEc2InstanceRecommendations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetExportEc2InstanceRecommendations ComputeOptimizerServiceExportEc2InstanceRecommendations = new(
        "ComputeOptimizerService.ExportEC2InstanceRecommendations");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceExportEc2InstanceRecommendations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceExportEc2InstanceRecommendations => onComputeOptimizerServiceExportEc2InstanceRecommendations(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceExportEc2InstanceRecommendations, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceExportEc2InstanceRecommendations) onComputeOptimizerServiceExportEc2InstanceRecommendations();
        else otherwise(Value);
    }
}
