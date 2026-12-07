using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Models;

public record EcsServiceRecommendationOption
{
    /// <summary>
    /// The memory size of the Amazon ECS service recommendation option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memory")]
    public int? Memory { get; init; }

    /// <summary>
    /// The CPU size of the Amazon ECS service recommendation option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cpu")]
    public int? Cpu { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savingsOpportunity")]
    public SavingsOpportunity? SavingsOpportunity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savingsOpportunityAfterDiscounts")]
    public EcsSavingsOpportunityAfterDiscounts? SavingsOpportunityAfterDiscounts { get; init; }

    /// <summary>
    /// An array of objects that describe the projected utilization metrics of the Amazon ECS service recommendation option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectedUtilizationMetrics")]
    public IReadOnlyList<EcsServiceProjectedUtilizationMetric>? ProjectedUtilizationMetrics { get; init; }

    /// <summary>
    /// The CPU and memory size recommendations for the containers within the task of your Amazon ECS service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerRecommendations")]
    public IReadOnlyList<ContainerRecommendation>? ContainerRecommendations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EcsServiceRecommendationOption? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Memory.ValueEquals(other.Memory)
            && Cpu.ValueEquals(other.Cpu)
            && SavingsOpportunity.ValueEquals(other.SavingsOpportunity)
            && SavingsOpportunityAfterDiscounts.ValueEquals(other.SavingsOpportunityAfterDiscounts)
            && ProjectedUtilizationMetrics.ValueEquals(other.ProjectedUtilizationMetrics)
            && ContainerRecommendations.ValueEquals(other.ContainerRecommendations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Memory);
        hash.AddValue(Cpu);
        hash.AddValue(SavingsOpportunity);
        hash.AddValue(SavingsOpportunityAfterDiscounts);
        hash.AddValue(ProjectedUtilizationMetrics);
        hash.AddValue(ContainerRecommendations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
