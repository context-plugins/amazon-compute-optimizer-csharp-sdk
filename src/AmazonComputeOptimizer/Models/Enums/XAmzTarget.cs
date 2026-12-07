using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget ComputeOptimizerAutomationServiceAssociateAccounts = new(
        "ComputeOptimizerAutomationService.AssociateAccounts");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceAssociateAccounts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceAssociateAccounts => onComputeOptimizerAutomationServiceAssociateAccounts(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceAssociateAccounts, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceAssociateAccounts) onComputeOptimizerAutomationServiceAssociateAccounts();
        else otherwise(Value);
    }
}
