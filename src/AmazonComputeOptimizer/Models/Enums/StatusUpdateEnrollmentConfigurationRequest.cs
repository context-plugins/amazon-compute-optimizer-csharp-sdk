using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The desired enrollment status. Active - Enables the Automation feature for your account. Inactive - Disables the Automation feature for your account and stops all of your automation rules. If you opt in again later, all rules will be inactive, and you must enable the rules you want to run. You must wait at least 24 hours after opting out to opt in again. The Pending and Failed options cannot be used to update the enrollment status of an account. They are returned in the response of a request to update the enrollment status of an account. If you are a member account, your account must be disass
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdateEnrollmentConfigurationRequest>))]
public sealed class StatusUpdateEnrollmentConfigurationRequest : OpenStringEnum<StatusUpdateEnrollmentConfigurationRequest>
{
    private StatusUpdateEnrollmentConfigurationRequest(string value) : base(value)
    {
    }

    public static readonly StatusUpdateEnrollmentConfigurationRequest Active = new("Active");

    public static readonly StatusUpdateEnrollmentConfigurationRequest Inactive = new("Inactive");

    public static readonly StatusUpdateEnrollmentConfigurationRequest Pending = new("Pending");

    public static readonly StatusUpdateEnrollmentConfigurationRequest Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<TResult> onPending,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ when this == Pending => onPending(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action onPending, Action onFailed, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else if (this == Pending) onPending();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
