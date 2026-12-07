using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record PutRecommendationPreferencesRequest
{
    /// <summary>
    /// The target resource type of the recommendation preference to create. The Ec2Instance option encompasses standalone instances and instances that are part of Auto Scaling groups. The AutoScalingGroup option encompasses only instances that are part of an Auto Scaling group.
    /// </summary>
    [JsonPropertyName("resourceType")]
    public required ResourceTypeVariantSwisbd ResourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scope")]
    public Scope? Scope { get; init; }

    /// <summary>
    /// The status of the enhanced infrastructure metrics recommendation preference to create or update. Specify the Active status to activate the preference, or specify Inactive to deactivate the preference. For more information, see Enhanced infrastructure metrics in the Compute Optimizer User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enhancedInfrastructureMetrics")]
    public EnhancedInfrastructureMetricsPutRecommendationPreferencesRequest? EnhancedInfrastructureMetrics { get; init; }

    /// <summary>
    /// The status of the inferred workload types recommendation preference to create or update. The inferred workload type feature is active by default. To deactivate it, create a recommendation preference. Specify the Inactive status to deactivate the feature, or specify Active to activate it. For more information, see Inferred workload types in the Compute Optimizer User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferredWorkloadTypes")]
    public InferredWorkloadTypesPutRecommendationPreferencesRequest? InferredWorkloadTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalMetricsPreference")]
    public ExternalMetricsPreference? ExternalMetricsPreference { get; init; }

    /// <summary>
    /// The preference to control the number of days the utilization metrics of the Amazon Web Services resource are analyzed. When this preference isn't specified, we use the default value DAYS_14. You can only set this preference for the Amazon EC2 instance, Auto Scaling group, Amazon EBS volume, Amazon ECS service on Fargate, Amazon RDS DB instance, and Aurora DB cluster storage resource types. Lookback period preferences for Amazon EC2 instances, Amazon EBS volumes, Amazon ECS services, Amazon RDS DB instances, and Aurora DB cluster storage resource types can be set at the organization, account, a
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookBackPeriod")]
    public LookBackPeriodPutRecommendationPreferencesRequest? LookBackPeriod { get; init; }

    /// <summary>
    /// The preference to control the resource’s CPU utilization threshold, CPU utilization headroom, and memory utilization headroom. When this preference isn't specified, we use the following default values. CPU utilization: P99_5 for threshold PERCENT_20 for headroom Memory utilization: PERCENT_20 for headroom You can only set CPU and memory utilization preferences for the Amazon EC2 instance resource type. The threshold setting isn’t available for memory utilization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("utilizationPreferences")]
    public IReadOnlyList<UtilizationPreference>? UtilizationPreferences { get; init; }

    /// <summary>
    /// The preference to control which resource type values are considered when generating rightsizing recommendations. You can specify this preference as a combination of include and exclude lists. You must specify either an includeList or excludeList. If the preference is an empty set of resource type values, an error occurs. You can only set this preference for the Amazon EC2 instance, Auto Scaling group, Amazon EBS volume, Amazon ECS service, Amazon RDS DB instance, and Aurora DB cluster storage resource types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preferredResources")]
    public IReadOnlyList<PreferredResource>? PreferredResources { get; init; }

    /// <summary>
    /// The status of the savings estimation mode preference to create or update. Specify the AfterDiscounts status to activate the preference, or specify BeforeDiscounts to deactivate the preference. Only the account manager or delegated administrator of your organization can activate this preference. For more information, see Savings estimation mode in the Compute Optimizer User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savingsEstimationMode")]
    public SavingsEstimationModePutRecommendationPreferencesRequest? SavingsEstimationMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutRecommendationPreferencesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceType.ValueEquals(other.ResourceType)
            && Scope.ValueEquals(other.Scope)
            && EnhancedInfrastructureMetrics.ValueEquals(other.EnhancedInfrastructureMetrics)
            && InferredWorkloadTypes.ValueEquals(other.InferredWorkloadTypes)
            && ExternalMetricsPreference.ValueEquals(other.ExternalMetricsPreference)
            && LookBackPeriod.ValueEquals(other.LookBackPeriod)
            && UtilizationPreferences.ValueEquals(other.UtilizationPreferences)
            && PreferredResources.ValueEquals(other.PreferredResources)
            && SavingsEstimationMode.ValueEquals(other.SavingsEstimationMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceType);
        hash.AddValue(Scope);
        hash.AddValue(EnhancedInfrastructureMetrics);
        hash.AddValue(InferredWorkloadTypes);
        hash.AddValue(ExternalMetricsPreference);
        hash.AddValue(LookBackPeriod);
        hash.AddValue(UtilizationPreferences);
        hash.AddValue(PreferredResources);
        hash.AddValue(SavingsEstimationMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
