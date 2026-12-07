using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// Describes the activation status of the enhanced infrastructure metrics preference. A status of Active confirms that the preference is applied in the latest recommendation refresh, and a status of Inactive confirms that it's not yet applied to recommendations. For more information, see Enhanced infrastructure metrics in the Compute Optimizer User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EnhancedInfrastructureMetrics>))]
public sealed class EnhancedInfrastructureMetrics : OpenStringEnum<EnhancedInfrastructureMetrics>
{
    private EnhancedInfrastructureMetrics(string value) : base(value)
    {
    }

    public static readonly EnhancedInfrastructureMetrics Active = new("Active");

    public static readonly EnhancedInfrastructureMetrics Inactive = new("Inactive");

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
