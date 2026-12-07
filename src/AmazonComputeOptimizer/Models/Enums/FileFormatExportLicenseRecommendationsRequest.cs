using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The format of the export file. A CSV file is the only export format currently supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FileFormatExportLicenseRecommendationsRequest>))]
public sealed class FileFormatExportLicenseRecommendationsRequest : OpenStringEnum<FileFormatExportLicenseRecommendationsRequest>
{
    private FileFormatExportLicenseRecommendationsRequest(string value) : base(value)
    {
    }

    public static readonly FileFormatExportLicenseRecommendationsRequest Csv = new("Csv");

    public TResult Match<TResult>(Func<TResult> onCsv, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Csv => onCsv(),
            _ => otherwise(Value)
        };

    public void Match(Action onCsv, Action<string> otherwise)
    {
        if (this == Csv) onCsv();
        else otherwise(Value);
    }
}
