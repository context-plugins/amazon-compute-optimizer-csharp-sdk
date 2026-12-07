using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Models;

public record ListAutomationEventsResponse
{
    /// <summary>
    /// The list of automation events that match the specified criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("automationEvents")]
    public IReadOnlyList<AutomationEvent>? AutomationEvents { get; init; }

    /// <summary>
    /// The token to use to retrieve the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListAutomationEventsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AutomationEvents.ValueEquals(other.AutomationEvents)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AutomationEvents);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
