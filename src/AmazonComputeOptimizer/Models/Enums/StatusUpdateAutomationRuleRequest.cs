using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The updated status of the automation rule. Can be Active or Inactive.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdateAutomationRuleRequest>))]
public sealed class StatusUpdateAutomationRuleRequest : OpenStringEnum<StatusUpdateAutomationRuleRequest>
{
    private StatusUpdateAutomationRuleRequest(string value) : base(value)
    {
    }

    public static readonly StatusUpdateAutomationRuleRequest Active = new("Active");

    public static readonly StatusUpdateAutomationRuleRequest Inactive = new("Inactive");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
