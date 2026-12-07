using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The format of the export file. The only export file format currently supported is Csv.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FileFormat>))]
public sealed class FileFormat : OpenStringEnum<FileFormat>
{
    private FileFormat(string value) : base(value)
    {
    }

    public static readonly FileFormat Csv = new("Csv");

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
