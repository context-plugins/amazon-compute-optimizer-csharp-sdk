using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetEnrollmentStatus>))]
public sealed class XAmzTargetGetEnrollmentStatus : OpenStringEnum<XAmzTargetGetEnrollmentStatus>
{
    private XAmzTargetGetEnrollmentStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetEnrollmentStatus ComputeOptimizerServiceGetEnrollmentStatus = new(
        "ComputeOptimizerService.GetEnrollmentStatus");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceGetEnrollmentStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ComputeOptimizerServiceGetEnrollmentStatus => onComputeOptimizerServiceGetEnrollmentStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceGetEnrollmentStatus, Action<string> otherwise)
    {
        if (this == ComputeOptimizerServiceGetEnrollmentStatus) onComputeOptimizerServiceGetEnrollmentStatus();
        else otherwise(Value);
    }
}
