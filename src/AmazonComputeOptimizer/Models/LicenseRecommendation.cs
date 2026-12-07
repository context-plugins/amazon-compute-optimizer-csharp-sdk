using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record LicenseRecommendation
{
    /// <summary>
    /// The ARN that identifies the Amazon EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceArn")]
    public string? ResourceArn { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID of the license.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentLicenseConfiguration")]
    public LicenseConfiguration? CurrentLicenseConfiguration { get; init; }

    /// <summary>
    /// The number of days for which utilization metrics were analyzed for an instance that runs on a license.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookbackPeriodInDays")]
    public double? LookbackPeriodInDays { get; init; }

    /// <summary>
    /// The timestamp of when the license recommendation was last generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastRefreshTimestamp")]
    public DateTimeOffset? LastRefreshTimestamp { get; init; }

    /// <summary>
    /// The finding classification for an instance that runs on a license. Findings include: InsufficentMetrics — When Compute Optimizer detects that your CloudWatch Application Insights isn't enabled or is enabled with insufficient permissions. NotOptimized — When Compute Optimizer detects that your EC2 infrastructure isn't using any of the SQL server license features you're paying for, a license is considered not optimized. Optimized — When Compute Optimizer detects that all specifications of your license meet the performance requirements of your workload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finding")]
    public FindingLicenseRecommendation? Finding { get; init; }

    /// <summary>
    /// The reason for the finding classification for an instance that runs on a license. Finding reason codes include: Optimized — All specifications of your license meet the performance requirements of your workload. LicenseOverprovisioned — A license is considered over-provisioned when your license can be downgraded while still meeting the performance requirements of your workload. InvalidCloudwatchApplicationInsights — CloudWatch Application Insights isn't configured properly. CloudwatchApplicationInsightsError — There is a CloudWatch Application Insights error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingReasonCodes")]
    public IReadOnlyList<FindingReasonCodeAwsComputeOptimizerOperationsApi>? FindingReasonCodes { get; init; }

    /// <summary>
    /// An array of objects that describe the license recommendation options.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("licenseRecommendationOptions")]
    public IReadOnlyList<LicenseRecommendationOption>? LicenseRecommendationOptions { get; init; }

    /// <summary>
    /// A list of tags assigned to an EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LicenseRecommendation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceArn.ValueEquals(other.ResourceArn)
            && AccountId.ValueEquals(other.AccountId)
            && CurrentLicenseConfiguration.ValueEquals(other.CurrentLicenseConfiguration)
            && LookbackPeriodInDays.ValueEquals(other.LookbackPeriodInDays)
            && LastRefreshTimestamp.ValueEquals(other.LastRefreshTimestamp)
            && Finding.ValueEquals(other.Finding)
            && FindingReasonCodes.ValueEquals(other.FindingReasonCodes)
            && LicenseRecommendationOptions.ValueEquals(other.LicenseRecommendationOptions)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceArn);
        hash.AddValue(AccountId);
        hash.AddValue(CurrentLicenseConfiguration);
        hash.AddValue(LookbackPeriodInDays);
        hash.AddValue(LastRefreshTimestamp);
        hash.AddValue(Finding);
        hash.AddValue(FindingReasonCodes);
        hash.AddValue(LicenseRecommendationOptions);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
