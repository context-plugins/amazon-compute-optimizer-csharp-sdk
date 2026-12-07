using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// Describes the Auto Scaling configuration methods for an Amazon ECS service. This affects the generated recommendations. For example, if Auto Scaling is configured on a service’s CPU, then Compute Optimizer doesn’t generate CPU size recommendations. The Auto Scaling configuration methods include: TARGET_TRACKING_SCALING_CPU — If the Amazon ECS service is configured to use target scaling on CPU, Compute Optimizer doesn't generate CPU recommendations. TARGET_TRACKING_SCALING_MEMORY — If the Amazon ECS service is configured to use target scaling on memory, Compute Optimizer doesn't generate memory
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoScalingConfiguration>))]
public sealed class AutoScalingConfiguration : OpenStringEnum<AutoScalingConfiguration>
{
    private AutoScalingConfiguration(string value) : base(value)
    {
    }

    public static readonly AutoScalingConfiguration TargetTrackingScalingCpu = new("TargetTrackingScalingCpu");

    public static readonly AutoScalingConfiguration TargetTrackingScalingMemory = new("TargetTrackingScalingMemory");

    public TResult Match<TResult>(Func<TResult> onTargetTrackingScalingCpu,
        Func<TResult> onTargetTrackingScalingMemory,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TargetTrackingScalingCpu => onTargetTrackingScalingCpu(),
            _ when this == TargetTrackingScalingMemory => onTargetTrackingScalingMemory(),
            _ => otherwise(Value)
        };

    public void Match(Action onTargetTrackingScalingCpu, Action onTargetTrackingScalingMemory, Action<string> otherwise)
    {
        if (this == TargetTrackingScalingCpu) onTargetTrackingScalingCpu();
        else if (this == TargetTrackingScalingMemory) onTargetTrackingScalingMemory();
        else otherwise(Value);
    }
}
