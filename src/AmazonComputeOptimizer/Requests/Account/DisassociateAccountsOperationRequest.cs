using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.Account;

/// <summary>
/// The inputs of the DisassociateAccounts operation.
/// </summary>
public sealed record DisassociateAccountsOperationRequest
{
    public required XAmzTargetDisassociateAccounts XAmzTarget { get; init; }
}
