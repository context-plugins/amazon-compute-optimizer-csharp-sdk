using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetLambdaFunctionRecommendations>))]
public sealed class XAmzTargetGetLambdaFunctionRecommendations : OpenStringEnum<XAmzTargetGetLambdaFunctionRecommendations>
{
    private XAmzTargetGetLambdaFunctionRecommendations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetLambdaFunctionRecommendations ComputeOptimizerServiceGetLambdaFunctionRecommendations = new(
        "ComputeOptimizerService.GetLambdaFunctionRecommendations");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceGetLambdaFunctionRecommendations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceGetLambdaFunctionRecommendations => onComputeOptimizerServiceGetLambdaFunctionRecommendations(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceGetLambdaFunctionRecommendations, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceGetLambdaFunctionRecommendations) onComputeOptimizerServiceGetLambdaFunctionRecommendations();
        else otherwise(Value);
    }
}
