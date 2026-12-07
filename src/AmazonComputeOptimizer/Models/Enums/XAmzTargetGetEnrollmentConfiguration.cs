using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetEnrollmentConfiguration>))]
public sealed class XAmzTargetGetEnrollmentConfiguration : OpenStringEnum<XAmzTargetGetEnrollmentConfiguration>
{
    private XAmzTargetGetEnrollmentConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetEnrollmentConfiguration ComputeOptimizerAutomationServiceGetEnrollmentConfiguration = new(
        "ComputeOptimizerAutomationService.GetEnrollmentConfiguration");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceGetEnrollmentConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceGetEnrollmentConfiguration => onComputeOptimizerAutomationServiceGetEnrollmentConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceGetEnrollmentConfiguration, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceGetEnrollmentConfiguration) onComputeOptimizerAutomationServiceGetEnrollmentConfiguration();
        else otherwise(Value);
    }
}
