using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetExportRdsDatabaseRecommendations>))]
public sealed class XAmzTargetExportRdsDatabaseRecommendations : OpenStringEnum<XAmzTargetExportRdsDatabaseRecommendations>
{
    private XAmzTargetExportRdsDatabaseRecommendations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetExportRdsDatabaseRecommendations ComputeOptimizerServiceExportRdsDatabaseRecommendations = new(
        "ComputeOptimizerService.ExportRDSDatabaseRecommendations");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceExportRdsDatabaseRecommendations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceExportRdsDatabaseRecommendations => onComputeOptimizerServiceExportRdsDatabaseRecommendations(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceExportRdsDatabaseRecommendations, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceExportRdsDatabaseRecommendations) onComputeOptimizerServiceExportRdsDatabaseRecommendations();
        else otherwise(Value);
    }
}
