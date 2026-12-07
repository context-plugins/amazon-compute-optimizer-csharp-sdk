using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAccounts>))]
public sealed class XAmzTargetListAccounts : OpenStringEnum<XAmzTargetListAccounts>
{
    private XAmzTargetListAccounts(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAccounts ComputeOptimizerAutomationServiceListAccounts = new(
        "ComputeOptimizerAutomationService.ListAccounts");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceListAccounts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceListAccounts => onComputeOptimizerAutomationServiceListAccounts(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceListAccounts, Action<string> otherwise)
    {
        if (this == ComputeOptimizerAutomationServiceListAccounts) onComputeOptimizerAutomationServiceListAccounts();
        else otherwise(Value);
    }
}
