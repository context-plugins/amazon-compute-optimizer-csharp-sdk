using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// Specifies whether the management account can create Automation rules that implement optimization actions for this account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OrganizationRuleMode>))]
public sealed class OrganizationRuleMode : OpenStringEnum<OrganizationRuleMode>
{
    private OrganizationRuleMode(string value) : base(value)
    {
    }

    public static readonly OrganizationRuleMode AnyAllowed = new("AnyAllowed");

    public static readonly OrganizationRuleMode NoneAllowed = new("NoneAllowed");

    public TResult Match<TResult>(Func<TResult> onAnyAllowed,
        Func<TResult> onNoneAllowed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AnyAllowed => onAnyAllowed(),
            _ when this == NoneAllowed => onNoneAllowed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnyAllowed, Action onNoneAllowed, Action<string> otherwise)
    {
        if (this == AnyAllowed) onAnyAllowed();
        else if (this == NoneAllowed) onNoneAllowed();
        else otherwise(Value);
    }
}
