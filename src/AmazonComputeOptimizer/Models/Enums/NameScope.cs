using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the scope. The following scopes are possible: Organization - Specifies that the recommendation preference applies at the organization level, for all member accounts of an organization. AccountId - Specifies that the recommendation preference applies at the account level, for all resources of a given resource type in an account. ResourceArn - Specifies that the recommendation preference applies at the individual resource level.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameScope>))]
public sealed class NameScope : OpenStringEnum<NameScope>
{
    private NameScope(string value) : base(value)
    {
    }

    public static readonly NameScope Organization = new("Organization");

    public static readonly NameScope AccountId = new("AccountId");

    public static readonly NameScope ResourceArn = new("ResourceArn");

    public TResult Match<TResult>(Func<TResult> onOrganization,
        Func<TResult> onAccountId,
        Func<TResult> onResourceArn,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Organization => onOrganization(),
            _ when this == AccountId => onAccountId(),
            _ when this == ResourceArn => onResourceArn(),
            _ => otherwise(Value)
        };

    public void Match(Action onOrganization, Action onAccountId, Action onResourceArn, Action<string> otherwise)
    {
        if (this == Organization) onOrganization();
        else if (this == AccountId) onAccountId();
        else if (this == ResourceArn) onResourceArn();
        else otherwise(Value);
    }
}
