using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The new enrollment status of the account. The following status options are available: Active - Opts in your account to the Compute Optimizer service. Compute Optimizer begins analyzing the configuration and utilization metrics of your Amazon Web Services resources after you opt in. For more information, see Metrics analyzed by Compute Optimizer in the Compute Optimizer User Guide. Inactive - Opts out your account from the Compute Optimizer service. Your account's recommendations and related metrics data will be deleted from Compute Optimizer after you opt out. The Pending and Failed options ca
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdateEnrollmentStatusRequest>))]
public sealed class StatusUpdateEnrollmentStatusRequest : OpenStringEnum<StatusUpdateEnrollmentStatusRequest>
{
    private StatusUpdateEnrollmentStatusRequest(string value) : base(value)
    {
    }

    public static readonly StatusUpdateEnrollmentStatusRequest Active = new("Active");

    public static readonly StatusUpdateEnrollmentStatusRequest Inactive = new("Inactive");

    public static readonly StatusUpdateEnrollmentStatusRequest Pending = new("Pending");

    public static readonly StatusUpdateEnrollmentStatusRequest Failed = new("Failed");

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
