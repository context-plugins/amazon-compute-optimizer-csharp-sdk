using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record AccountInfo
{
    /// <summary>
    /// The ID of the Amazon Web Services account.
    /// </summary>
    [JsonPropertyName("accountId")]
    public required string AccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The enrollment status of the account: Active, Inactive, Pending, or Failed.
    /// </summary>
    [JsonPropertyName("status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether the management account can create Automation rules that implement optimization actions for this account.
    /// </summary>
    [JsonPropertyName("organizationRuleMode")]
    public required OrganizationRuleMode OrganizationRuleMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason for the current Automation enrollment status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The timestamp when the account's Automation enrollment status was last updated.
    /// </summary>
    [JsonPropertyName("lastUpdatedTimestamp")]
    public required string LastUpdatedTimestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
