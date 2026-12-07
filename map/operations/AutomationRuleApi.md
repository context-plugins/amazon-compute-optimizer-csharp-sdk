<!-- Generated file — do not edit; regenerated with the SDK. -->

# AutomationRuleApi — operations

Accessor: `client.AutomationRuleApi` · Source: `src/AmazonComputeOptimizer/Api/AutomationRuleApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAutomationRule

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAutomationRule(CreateAutomationRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateAutomationRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAutomationRuleOperationRequest` | `src/AmazonComputeOptimizer/Requests/AutomationRuleApi/CreateAutomationRuleOperationRequest.cs` |
| `XAmzTargetAwsComputeOptimizerAutomationRuleApi` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetAwsComputeOptimizerAutomationRuleApi.cs` |
| `CreateAutomationRuleError` | `src/AmazonComputeOptimizer/Errors/CreateAutomationRuleError.cs` |

### DeleteAutomationRule

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAutomationRule(DeleteAutomationRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteAutomationRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAutomationRuleOperationRequest` | `src/AmazonComputeOptimizer/Requests/AutomationRuleApi/DeleteAutomationRuleOperationRequest.cs` |
| `XAmzTargetDeleteAutomationRule` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetDeleteAutomationRule.cs` |
| `DeleteAutomationRuleError` | `src/AmazonComputeOptimizer/Errors/DeleteAutomationRuleError.cs` |

### GetAutomationRule

- **Auth**: `options.Sigv4`
- **Signature**: `GetAutomationRule(GetAutomationRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetAutomationRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAutomationRuleOperationRequest` | `src/AmazonComputeOptimizer/Requests/AutomationRuleApi/GetAutomationRuleOperationRequest.cs` |
| `XAmzTargetGetAutomationRule` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetGetAutomationRule.cs` |
| `GetAutomationRuleError` | `src/AmazonComputeOptimizer/Errors/GetAutomationRuleError.cs` |

### ListAutomationRules

- **Auth**: `options.Sigv4`
- **Signature**: `ListAutomationRules(ListAutomationRulesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAutomationRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAutomationRulesOperationRequest` | `src/AmazonComputeOptimizer/Requests/AutomationRuleApi/ListAutomationRulesOperationRequest.cs` |
| `XAmzTargetListAutomationRules` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetListAutomationRules.cs` |
| `ListAutomationRulesError` | `src/AmazonComputeOptimizer/Errors/ListAutomationRulesError.cs` |

### UpdateAutomationRule

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAutomationRule(UpdateAutomationRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateAutomationRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAutomationRuleOperationRequest` | `src/AmazonComputeOptimizer/Requests/AutomationRuleApi/UpdateAutomationRuleOperationRequest.cs` |
| `XAmzTargetUpdateAutomationRule` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetUpdateAutomationRule.cs` |
| `UpdateAutomationRuleError` | `src/AmazonComputeOptimizer/Errors/UpdateAutomationRuleError.cs` |

