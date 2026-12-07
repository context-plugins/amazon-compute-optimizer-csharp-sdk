using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetRdsDatabaseRecommendations>))]
public sealed class XAmzTargetGetRdsDatabaseRecommendations : OpenStringEnum<XAmzTargetGetRdsDatabaseRecommendations>
{
    private XAmzTargetGetRdsDatabaseRecommendations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetRdsDatabaseRecommendations ComputeOptimizerServiceGetRdsDatabaseRecommendations = new(
        "ComputeOptimizerService.GetRDSDatabaseRecommendations");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceGetRdsDatabaseRecommendations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceGetRdsDatabaseRecommendations => onComputeOptimizerServiceGetRdsDatabaseRecommendations(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceGetRdsDatabaseRecommendations, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceGetRdsDatabaseRecommendations) onComputeOptimizerServiceGetRdsDatabaseRecommendations();
        else otherwise(Value);
    }
}
