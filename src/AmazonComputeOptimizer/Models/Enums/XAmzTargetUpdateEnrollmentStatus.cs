using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateEnrollmentStatus>))]
public sealed class XAmzTargetUpdateEnrollmentStatus : OpenStringEnum<XAmzTargetUpdateEnrollmentStatus>
{
    private XAmzTargetUpdateEnrollmentStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateEnrollmentStatus ComputeOptimizerServiceUpdateEnrollmentStatus = new(
        "ComputeOptimizerService.UpdateEnrollmentStatus");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceUpdateEnrollmentStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceUpdateEnrollmentStatus => onComputeOptimizerServiceUpdateEnrollmentStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceUpdateEnrollmentStatus, Action<string> otherwise)
    {
        if (this == ComputeOptimizerServiceUpdateEnrollmentStatus) onComputeOptimizerServiceUpdateEnrollmentStatus();
        else otherwise(Value);
    }
}
