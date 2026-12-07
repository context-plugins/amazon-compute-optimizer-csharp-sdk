using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The status code for Compute Optimizer's integration with an external metrics provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCode>))]
public sealed class StatusCode : OpenStringEnum<StatusCode>
{
    private StatusCode(string value) : base(value)
    {
    }

    public static readonly StatusCode NoExternalMetricSet = new("NO_EXTERNAL_METRIC_SET");

    public static readonly StatusCode IntegrationSuccess = new("INTEGRATION_SUCCESS");

    public static readonly StatusCode DatadogIntegrationError = new("DATADOG_INTEGRATION_ERROR");

    public static readonly StatusCode DynatraceIntegrationError = new("DYNATRACE_INTEGRATION_ERROR");

    public static readonly StatusCode NewrelicIntegrationError = new("NEWRELIC_INTEGRATION_ERROR");

    public static readonly StatusCode InstanaIntegrationError = new("INSTANA_INTEGRATION_ERROR");

    public static readonly StatusCode InsufficientDatadogMetrics = new("INSUFFICIENT_DATADOG_METRICS");

    public static readonly StatusCode InsufficientDynatraceMetrics = new("INSUFFICIENT_DYNATRACE_METRICS");

    public static readonly StatusCode InsufficientNewrelicMetrics = new("INSUFFICIENT_NEWRELIC_METRICS");

    public static readonly StatusCode InsufficientInstanaMetrics = new("INSUFFICIENT_INSTANA_METRICS");

    public TResult Match<TResult>(Func<TResult> onNoExternalMetricSet,
        Func<TResult> onIntegrationSuccess,
        Func<TResult> onDatadogIntegrationError,
        Func<TResult> onDynatraceIntegrationError,
        Func<TResult> onNewrelicIntegrationError,
        Func<TResult> onInstanaIntegrationError,
        Func<TResult> onInsufficientDatadogMetrics,
        Func<TResult> onInsufficientDynatraceMetrics,
        Func<TResult> onInsufficientNewrelicMetrics,
        Func<TResult> onInsufficientInstanaMetrics,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoExternalMetricSet => onNoExternalMetricSet(),
            _ when this == IntegrationSuccess => onIntegrationSuccess(),
            _ when this == DatadogIntegrationError => onDatadogIntegrationError(),
            _ when this == DynatraceIntegrationError => onDynatraceIntegrationError(),
            _ when this == NewrelicIntegrationError => onNewrelicIntegrationError(),
            _ when this == InstanaIntegrationError => onInstanaIntegrationError(),
            _ when this == InsufficientDatadogMetrics => onInsufficientDatadogMetrics(),
            _ when this == InsufficientDynatraceMetrics => onInsufficientDynatraceMetrics(),
            _ when this == InsufficientNewrelicMetrics => onInsufficientNewrelicMetrics(),
            _ when this == InsufficientInstanaMetrics => onInsufficientInstanaMetrics(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoExternalMetricSet,
        Action onIntegrationSuccess,
        Action onDatadogIntegrationError,
        Action onDynatraceIntegrationError,
        Action onNewrelicIntegrationError,
        Action onInstanaIntegrationError,
        Action onInsufficientDatadogMetrics,
        Action onInsufficientDynatraceMetrics,
        Action onInsufficientNewrelicMetrics,
        Action onInsufficientInstanaMetrics,
        Action<string> otherwise)
    {
        if (this == NoExternalMetricSet) onNoExternalMetricSet();
        else if (this == IntegrationSuccess) onIntegrationSuccess();
        else if (this == DatadogIntegrationError) onDatadogIntegrationError();
        else if (this == DynatraceIntegrationError) onDynatraceIntegrationError();
        else if (this == NewrelicIntegrationError) onNewrelicIntegrationError();
        else if (this == InstanaIntegrationError) onInstanaIntegrationError();
        else if (this == InsufficientDatadogMetrics) onInsufficientDatadogMetrics();
        else if (this == InsufficientDynatraceMetrics) onInsufficientDynatraceMetrics();
        else if (this == InsufficientNewrelicMetrics) onInsufficientNewrelicMetrics();
        else if (this == InsufficientInstanaMetrics) onInsufficientInstanaMetrics();
        else otherwise(Value);
    }
}
