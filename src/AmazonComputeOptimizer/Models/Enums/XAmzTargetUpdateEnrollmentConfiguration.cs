using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateEnrollmentConfiguration>))]
public sealed class XAmzTargetUpdateEnrollmentConfiguration : OpenStringEnum<XAmzTargetUpdateEnrollmentConfiguration>
{
    private XAmzTargetUpdateEnrollmentConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateEnrollmentConfiguration ComputeOptimizerAutomationServiceUpdateEnrollmentConfiguration = new(
        "ComputeOptimizerAutomationService.UpdateEnrollmentConfiguration");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceUpdateEnrollmentConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceUpdateEnrollmentConfiguration => onComputeOptimizerAutomationServiceUpdateEnrollmentConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceUpdateEnrollmentConfiguration, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceUpdateEnrollmentConfiguration) onComputeOptimizerAutomationServiceUpdateEnrollmentConfiguration();
        else otherwise(Value);
    }
}
