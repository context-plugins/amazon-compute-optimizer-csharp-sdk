using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record ExportEc2InstanceRecommendationsRequest
{
    /// <summary>
    /// The IDs of the Amazon Web Services accounts for which to export instance recommendations. If your account is the management account of an organization, use this parameter to specify the member account for which you want to export recommendations. This parameter cannot be specified together with the include member accounts parameter. The parameters are mutually exclusive. Recommendations for member accounts are not included in the export if this parameter, or the include member accounts parameter, is omitted. You can specify multiple account IDs per request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountIds")]
    public IReadOnlyList<string>? AccountIds { get; init; }

    /// <summary>
    /// An array of objects to specify a filter that exports a more specific set of instance recommendations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filters")]
    public IReadOnlyList<Filter>? Filters { get; init; }

    /// <summary>
    /// The recommendations data to include in the export file. For more information about the fields that can be exported, see Exported files in the Compute Optimizer User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldsToExport")]
    public IReadOnlyList<FieldsToExportExportEc2InstanceRecommendationsRequest>? FieldsToExport { get; init; }

    [JsonPropertyName("s3DestinationConfig")]
    public required S3DestinationConfig S3DestinationConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The format of the export file. The only export file format currently supported is Csv.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileFormat")]
    public FileFormat? FileFormat { get; init; }

    /// <summary>
    /// Indicates whether to include recommendations for resources in all member accounts of the organization if your account is the management account of an organization. The member accounts must also be opted in to Compute Optimizer, and trusted access for Compute Optimizer must be enabled in the organization account. For more information, see Compute Optimizer and Amazon Web Services Organizations trusted access in the Compute Optimizer User Guide. Recommendations for member accounts of the organization are not included in the export file if this parameter is omitted. Recommendations for member acc
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeMemberAccounts")]
    public bool? IncludeMemberAccounts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendationPreferences")]
    public RecommendationPreferences? RecommendationPreferences { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExportEc2InstanceRecommendationsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountIds.ValueEquals(other.AccountIds)
            && Filters.ValueEquals(other.Filters)
            && FieldsToExport.ValueEquals(other.FieldsToExport)
            && S3DestinationConfig.ValueEquals(other.S3DestinationConfig)
            && FileFormat.ValueEquals(other.FileFormat)
            && IncludeMemberAccounts.ValueEquals(other.IncludeMemberAccounts)
            && RecommendationPreferences.ValueEquals(other.RecommendationPreferences)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountIds);
        hash.AddValue(Filters);
        hash.AddValue(FieldsToExport);
        hash.AddValue(S3DestinationConfig);
        hash.AddValue(FileFormat);
        hash.AddValue(IncludeMemberAccounts);
        hash.AddValue(RecommendationPreferences);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
