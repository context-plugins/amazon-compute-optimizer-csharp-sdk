using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// Describes the activation status of the inferred workload types preference. A status of Active confirms that the preference is applied in the latest recommendation refresh. A status of Inactive confirms that it's not yet applied to recommendations.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InferredWorkloadTypes>))]
public sealed class InferredWorkloadTypes : OpenStringEnum<InferredWorkloadTypes>
{
    private InferredWorkloadTypes(string value) : base(value)
    {
    }

    public static readonly InferredWorkloadTypes Active = new("Active");

    public static readonly InferredWorkloadTypes Inactive = new("Inactive");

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
