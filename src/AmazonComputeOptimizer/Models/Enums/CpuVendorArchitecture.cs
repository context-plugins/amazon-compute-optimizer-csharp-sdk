using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CpuVendorArchitecture>))]
public sealed class CpuVendorArchitecture : OpenStringEnum<CpuVendorArchitecture>
{
    private CpuVendorArchitecture(string value) : base(value)
    {
    }

    public static readonly CpuVendorArchitecture AwsArm64 = new("AWS_ARM64");

    public static readonly CpuVendorArchitecture Current = new("CURRENT");

    public TResult Match<TResult>(Func<TResult> onAwsArm64, Func<TResult> onCurrent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsArm64 => onAwsArm64(),
            _ when this == Current => onCurrent(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsArm64, Action onCurrent, Action<string> otherwise)
    {
        if (this == AwsArm64) onAwsArm64();
        else if (this == Current) onCurrent();
        else otherwise(Value);
    }
}
