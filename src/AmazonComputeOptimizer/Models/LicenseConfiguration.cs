using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record LicenseConfiguration
{
    /// <summary>
    /// The current number of cores associated with the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfCores")]
    public int? NumberOfCores { get; init; }

    /// <summary>
    /// The instance type used in the license.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceType")]
    public string? InstanceType { get; init; }

    /// <summary>
    /// The operating system of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operatingSystem")]
    public string? OperatingSystem { get; init; }

    /// <summary>
    /// The edition of the license for the application that runs on the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("licenseEdition")]
    public LicenseEdition? LicenseEdition { get; init; }

    /// <summary>
    /// The name of the license for the application that runs on the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("licenseName")]
    public LicenseName? LicenseName { get; init; }

    /// <summary>
    /// The license type associated with the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("licenseModel")]
    public LicenseModel? LicenseModel { get; init; }

    /// <summary>
    /// The version of the license for the application that runs on the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("licenseVersion")]
    public string? LicenseVersion { get; init; }

    /// <summary>
    /// The list of metric sources required to generate recommendations for commercial software licenses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metricsSource")]
    public IReadOnlyList<MetricSource>? MetricsSource { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LicenseConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NumberOfCores.ValueEquals(other.NumberOfCores)
            && InstanceType.ValueEquals(other.InstanceType)
            && OperatingSystem.ValueEquals(other.OperatingSystem)
            && LicenseEdition.ValueEquals(other.LicenseEdition)
            && LicenseName.ValueEquals(other.LicenseName)
            && LicenseModel.ValueEquals(other.LicenseModel)
            && LicenseVersion.ValueEquals(other.LicenseVersion)
            && MetricsSource.ValueEquals(other.MetricsSource)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NumberOfCores);
        hash.AddValue(InstanceType);
        hash.AddValue(OperatingSystem);
        hash.AddValue(LicenseEdition);
        hash.AddValue(LicenseName);
        hash.AddValue(LicenseModel);
        hash.AddValue(LicenseVersion);
        hash.AddValue(MetricsSource);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
