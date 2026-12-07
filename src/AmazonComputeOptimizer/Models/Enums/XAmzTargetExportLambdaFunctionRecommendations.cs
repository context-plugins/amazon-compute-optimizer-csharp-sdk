using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetExportLambdaFunctionRecommendations>))]
public sealed class XAmzTargetExportLambdaFunctionRecommendations : OpenStringEnum<XAmzTargetExportLambdaFunctionRecommendations>
{
    private XAmzTargetExportLambdaFunctionRecommendations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetExportLambdaFunctionRecommendations ComputeOptimizerServiceExportLambdaFunctionRecommendations = new(
        "ComputeOptimizerService.ExportLambdaFunctionRecommendations");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceExportLambdaFunctionRecommendations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceExportLambdaFunctionRecommendations => onComputeOptimizerServiceExportLambdaFunctionRecommendations(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceExportLambdaFunctionRecommendations, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceExportLambdaFunctionRecommendations) onComputeOptimizerServiceExportLambdaFunctionRecommendations();
        else otherwise(Value);
    }
}
