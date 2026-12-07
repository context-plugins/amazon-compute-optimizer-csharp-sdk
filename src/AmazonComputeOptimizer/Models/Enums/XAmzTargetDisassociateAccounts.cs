using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisassociateAccounts>))]
public sealed class XAmzTargetDisassociateAccounts : OpenStringEnum<XAmzTargetDisassociateAccounts>
{
    private XAmzTargetDisassociateAccounts(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisassociateAccounts ComputeOptimizerAutomationServiceDisassociateAccounts = new(
        "ComputeOptimizerAutomationService.DisassociateAccounts");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceDisassociateAccounts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceDisassociateAccounts => onComputeOptimizerAutomationServiceDisassociateAccounts(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceDisassociateAccounts, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceDisassociateAccounts) onComputeOptimizerAutomationServiceDisassociateAccounts();
        else otherwise(Value);
    }
}
