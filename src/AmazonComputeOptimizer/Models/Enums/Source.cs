using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// Contains the source options for external metrics preferences.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Source>))]
public sealed class Source : OpenStringEnum<Source>
{
    private Source(string value) : base(value)
    {
    }

    public static readonly Source Datadog = new("Datadog");

    public static readonly Source Dynatrace = new("Dynatrace");

    public static readonly Source NewRelic = new("NewRelic");

    public static readonly Source Instana = new("Instana");

    public TResult Match<TResult>(Func<TResult> onDatadog,
        Func<TResult> onDynatrace,
        Func<TResult> onNewRelic,
        Func<TResult> onInstana,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Datadog => onDatadog(),
            _ when this == Dynatrace => onDynatrace(),
            _ when this == NewRelic => onNewRelic(),
            _ when this == Instana => onInstana(),
            _ => otherwise(Value)
        };

    public void Match(Action onDatadog,
        Action onDynatrace,
        Action onNewRelic,
        Action onInstana,
        Action<string> otherwise)
    {
        if (this == Datadog) onDatadog();
        else if (this == Dynatrace) onDynatrace();
        else if (this == NewRelic) onNewRelic();
        else if (this == Instana) onInstana();
        else otherwise(Value);
    }
}
