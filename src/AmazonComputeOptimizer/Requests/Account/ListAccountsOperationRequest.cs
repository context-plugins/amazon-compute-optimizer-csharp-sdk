using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.Account;

/// <summary>
/// The inputs of the ListAccounts operation.
/// </summary>
public sealed record ListAccountsOperationRequest
{
    public required XAmzTargetListAccounts XAmzTarget { get; init; }
}
