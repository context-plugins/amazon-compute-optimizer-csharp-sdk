using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The type of step.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StepType>))]
public sealed class StepType : OpenStringEnum<StepType>
{
    private StepType(string value) : base(value)
    {
    }

    public static readonly StepType CreateEbsSnapshot = new("CreateEbsSnapshot");

    public static readonly StepType DeleteEbsVolume = new("DeleteEbsVolume");

    public static readonly StepType ModifyEbsVolume = new("ModifyEbsVolume");

    public static readonly StepType CreateEbsVolume = new("CreateEbsVolume");

    public TResult Match<TResult>(Func<TResult> onCreateEbsSnapshot,
        Func<TResult> onDeleteEbsVolume,
        Func<TResult> onModifyEbsVolume,
        Func<TResult> onCreateEbsVolume,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateEbsSnapshot => onCreateEbsSnapshot(),
            _ when this == DeleteEbsVolume => onDeleteEbsVolume(),
            _ when this == ModifyEbsVolume => onModifyEbsVolume(),
            _ when this == CreateEbsVolume => onCreateEbsVolume(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateEbsSnapshot,
        Action onDeleteEbsVolume,
        Action onModifyEbsVolume,
        Action onCreateEbsVolume,
        Action<string> otherwise)
    {
        if (this == CreateEbsSnapshot) onCreateEbsSnapshot();
        else if (this == DeleteEbsVolume) onDeleteEbsVolume();
        else if (this == ModifyEbsVolume) onModifyEbsVolume();
        else if (this == CreateEbsVolume) onCreateEbsVolume();
        else otherwise(Value);
    }
}
