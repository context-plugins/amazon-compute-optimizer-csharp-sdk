<!-- Generated file — do not edit; regenerated with the SDK. -->

# AutomationEventApi — operations

Accessor: `client.AutomationEventApi` · Source: `src/AmazonComputeOptimizer/Api/AutomationEventApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetAutomationEvent

- **Auth**: `options.Sigv4`
- **Signature**: `GetAutomationEvent(GetAutomationEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetAutomationEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAutomationEventOperationRequest` | `src/AmazonComputeOptimizer/Requests/AutomationEventApi/GetAutomationEventOperationRequest.cs` |
| `XAmzTargetAwsComputeOptimizerAutomationEventApi` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetAwsComputeOptimizerAutomationEventApi.cs` |
| `GetAutomationEventError` | `src/AmazonComputeOptimizer/Errors/GetAutomationEventError.cs` |

### ListAutomationEvents

- **Auth**: `options.Sigv4`
- **Signature**: `ListAutomationEvents(ListAutomationEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAutomationEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAutomationEventsOperationRequest` | `src/AmazonComputeOptimizer/Requests/AutomationEventApi/ListAutomationEventsOperationRequest.cs` |
| `XAmzTargetListAutomationEvents` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetListAutomationEvents.cs` |
| `ListAutomationEventsError` | `src/AmazonComputeOptimizer/Errors/ListAutomationEventsError.cs` |

### StartAutomationEvent

- **Auth**: `options.Sigv4`
- **Signature**: `StartAutomationEvent(StartAutomationEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartAutomationEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartAutomationEventOperationRequest` | `src/AmazonComputeOptimizer/Requests/AutomationEventApi/StartAutomationEventOperationRequest.cs` |
| `XAmzTargetStartAutomationEvent` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetStartAutomationEvent.cs` |
| `StartAutomationEventError` | `src/AmazonComputeOptimizer/Errors/StartAutomationEventError.cs` |

