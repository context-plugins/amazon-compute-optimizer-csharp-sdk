using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetEnrollmentStatusesForOrganization>))]
public sealed class XAmzTargetGetEnrollmentStatusesForOrganization : OpenStringEnum<XAmzTargetGetEnrollmentStatusesForOrganization>
{
    private XAmzTargetGetEnrollmentStatusesForOrganization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetEnrollmentStatusesForOrganization ComputeOptimizerServiceGetEnrollmentStatusesForOrganization = new(
        "ComputeOptimizerService.GetEnrollmentStatusesForOrganization");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceGetEnrollmentStatusesForOrganization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceGetEnrollmentStatusesForOrganization => onComputeOptimizerServiceGetEnrollmentStatusesForOrganization(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceGetEnrollmentStatusesForOrganization, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceGetEnrollmentStatusesForOrganization) onComputeOptimizerServiceGetEnrollmentStatusesForOrganization();
        else otherwise(Value);
    }
}
