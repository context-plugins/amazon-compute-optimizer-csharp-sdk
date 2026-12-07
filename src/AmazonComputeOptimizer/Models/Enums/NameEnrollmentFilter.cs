using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the filter. Specify Status to return accounts with a specific enrollment status (for example, Active).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameEnrollmentFilter>))]
public sealed class NameEnrollmentFilter : OpenStringEnum<NameEnrollmentFilter>
{
    private NameEnrollmentFilter(string value) : base(value)
    {
    }

    public static readonly NameEnrollmentFilter Status = new("Status");

    public TResult Match<TResult>(Func<TResult> onStatus, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Status => onStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onStatus, Action<string> otherwise)
    {
        if (this == Status) onStatus();
        else otherwise(Value);
    }
}
