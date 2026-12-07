using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The current status of the automation rule. Can be Active or Inactive.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCreateAutomationRuleResponse>))]
public sealed class StatusCreateAutomationRuleResponse : OpenStringEnum<StatusCreateAutomationRuleResponse>
{
    private StatusCreateAutomationRuleResponse(string value) : base(value)
    {
    }

    public static readonly StatusCreateAutomationRuleResponse Active = new("Active");

    public static readonly StatusCreateAutomationRuleResponse Inactive = new("Inactive");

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
