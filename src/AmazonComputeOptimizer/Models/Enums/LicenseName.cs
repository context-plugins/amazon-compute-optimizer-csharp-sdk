using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The name of the license for the application that runs on the instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LicenseName>))]
public sealed class LicenseName : OpenStringEnum<LicenseName>
{
    private LicenseName(string value) : base(value)
    {
    }

    public static readonly LicenseName SqlServer = new("SQLServer");

    public TResult Match<TResult>(Func<TResult> onSqlServer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SqlServer => onSqlServer(),
            _ => otherwise(Value)
        };

    public void Match(Action onSqlServer, Action<string> otherwise)
    {
        if (this == SqlServer) onSqlServer();
        else otherwise(Value);
    }
}
