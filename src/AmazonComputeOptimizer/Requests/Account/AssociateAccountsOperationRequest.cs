using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.Account;

/// <summary>
/// The inputs of the AssociateAccounts operation.
/// </summary>
public sealed record AssociateAccountsOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
