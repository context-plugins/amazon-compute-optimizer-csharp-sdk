using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record ExportRdsDatabaseRecommendationsRequest
{
    /// <summary>
    /// The Amazon Web Services account IDs for the export Amazon Aurora and RDS database recommendations. If your account is the management account or the delegated administrator of an organization, use this parameter to specify the member account you want to export recommendations to. This parameter can't be specified together with the include member accounts parameter. The parameters are mutually exclusive. If this parameter or the include member accounts parameter is omitted, the recommendations for member accounts aren't included in the export. You can specify multiple account IDs per request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountIds")]
    public IReadOnlyList<string>? AccountIds { get; init; }

    /// <summary>
    /// An array of objects to specify a filter that exports a more specific set of Amazon Aurora and RDS recommendations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filters")]
    public IReadOnlyList<RdsdbRecommendationFilter>? Filters { get; init; }

    /// <summary>
    /// The recommendations data to include in the export file. For more information about the fields that can be exported, see Exported files in the Compute Optimizer User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldsToExport")]
    public IReadOnlyList<FieldsToExportExportRdsDatabaseRecommendationsRequest>? FieldsToExport { get; init; }

    [JsonPropertyName("s3DestinationConfig")]
    public required S3DestinationConfig S3DestinationConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The format of the export file. The CSV file is the only export file format currently supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileFormat")]
    public FileFormatExportEcsServiceRecommendationsRequest? FileFormat { get; init; }

    /// <summary>
    /// If your account is the management account or the delegated administrator of an organization, this parameter indicates whether to include recommendations for resources in all member accounts of the organization. The member accounts must also be opted in to Compute Optimizer, and trusted access for Compute Optimizer must be enabled in the organization account. For more information, see Compute Optimizer and Amazon Web Services Organizations trusted access in the Compute Optimizer User Guide. If this parameter is omitted, recommendations for member accounts of the organization aren't included in
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeMemberAccounts")]
    public bool? IncludeMemberAccounts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendationPreferences")]
    public RecommendationPreferences? RecommendationPreferences { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExportRdsDatabaseRecommendationsRequest? other)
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
