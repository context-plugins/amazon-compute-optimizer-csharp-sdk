using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FindingReasonCodeLambdaFunctionRecommendation>))]
public sealed class FindingReasonCodeLambdaFunctionRecommendation : OpenStringEnum<FindingReasonCodeLambdaFunctionRecommendation>
{
    private FindingReasonCodeLambdaFunctionRecommendation(string value) : base(value)
    {
    }

    public static readonly FindingReasonCodeLambdaFunctionRecommendation MemoryOverprovisioned = new(
        "MemoryOverprovisioned");

    public static readonly FindingReasonCodeLambdaFunctionRecommendation MemoryUnderprovisioned = new(
        "MemoryUnderprovisioned");

    public static readonly FindingReasonCodeLambdaFunctionRecommendation InsufficientData = new("InsufficientData");

    public static readonly FindingReasonCodeLambdaFunctionRecommendation Inconclusive = new("Inconclusive");

    public TResult Match<TResult>(Func<TResult> onMemoryOverprovisioned,
        Func<TResult> onMemoryUnderprovisioned,
        Func<TResult> onInsufficientData,
        Func<TResult> onInconclusive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MemoryOverprovisioned => onMemoryOverprovisioned(),
            _ when this == MemoryUnderprovisioned => onMemoryUnderprovisioned(),
            _ when this == InsufficientData => onInsufficientData(),
            _ when this == Inconclusive => onInconclusive(),
            _ => otherwise(Value)
        };

    public void Match(Action onMemoryOverprovisioned,
        Action onMemoryUnderprovisioned,
        Action onInsufficientData,
        Action onInconclusive,
        Action<string> otherwise)
    {
        if (this == MemoryOverprovisioned) onMemoryOverprovisioned();
        else if (this == MemoryUnderprovisioned) onMemoryUnderprovisioned();
        else if (this == InsufficientData) onInsufficientData();
        else if (this == Inconclusive) onInconclusive();
        else otherwise(Value);
    }
}
