<!-- Generated file — do not edit; regenerated with the SDK. -->

# Account — operations

Accessor: `client.Account` · Source: `src/AmazonComputeOptimizer/Api/Account.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateAccounts

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateAccounts(AssociateAccountsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AssociateAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateAccountsOperationRequest` | `src/AmazonComputeOptimizer/Requests/Account/AssociateAccountsOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTarget.cs` |
| `AssociateAccountsError` | `src/AmazonComputeOptimizer/Errors/AssociateAccountsError.cs` |

### DisassociateAccounts

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateAccounts(DisassociateAccountsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DisassociateAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateAccountsOperationRequest` | `src/AmazonComputeOptimizer/Requests/Account/DisassociateAccountsOperationRequest.cs` |
| `XAmzTargetDisassociateAccounts` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetDisassociateAccounts.cs` |
| `DisassociateAccountsError` | `src/AmazonComputeOptimizer/Errors/DisassociateAccountsError.cs` |

### ListAccounts

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccounts(ListAccountsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccountsOperationRequest` | `src/AmazonComputeOptimizer/Requests/Account/ListAccountsOperationRequest.cs` |
| `XAmzTargetListAccounts` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetListAccounts.cs` |
| `ListAccountsError` | `src/AmazonComputeOptimizer/Errors/ListAccountsError.cs` |

