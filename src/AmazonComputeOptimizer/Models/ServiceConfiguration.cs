using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record ServiceConfiguration
{
    /// <summary>
    /// The amount of memory used by the tasks in the Amazon ECS service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memory")]
    public int? Memory { get; init; }

    /// <summary>
    /// The number of CPU units used by the tasks in the Amazon ECS service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cpu")]
    public int? Cpu { get; init; }

    /// <summary>
    /// The container configurations within a task of an Amazon ECS service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerConfigurations")]
    public IReadOnlyList<ContainerConfiguration>? ContainerConfigurations { get; init; }

    /// <summary>
    /// Describes the Auto Scaling configuration methods for an Amazon ECS service. This affects the generated recommendations. For example, if Auto Scaling is configured on a service’s CPU, then Compute Optimizer doesn’t generate CPU size recommendations. The Auto Scaling configuration methods include: TARGET_TRACKING_SCALING_CPU — If the Amazon ECS service is configured to use target scaling on CPU, Compute Optimizer doesn't generate CPU recommendations. TARGET_TRACKING_SCALING_MEMORY — If the Amazon ECS service is configured to use target scaling on memory, Compute Optimizer doesn't generate memory
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingConfiguration")]
    public AutoScalingConfiguration? AutoScalingConfiguration { get; init; }

    /// <summary>
    /// The task definition ARN used by the tasks in the Amazon ECS service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskDefinitionArn")]
    public string? TaskDefinitionArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Memory.ValueEquals(other.Memory)
            && Cpu.ValueEquals(other.Cpu)
            && ContainerConfigurations.ValueEquals(other.ContainerConfigurations)
            && AutoScalingConfiguration.ValueEquals(other.AutoScalingConfiguration)
            && TaskDefinitionArn.ValueEquals(other.TaskDefinitionArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Memory);
        hash.AddValue(Cpu);
        hash.AddValue(ContainerConfigurations);
        hash.AddValue(AutoScalingConfiguration);
        hash.AddValue(TaskDefinitionArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
