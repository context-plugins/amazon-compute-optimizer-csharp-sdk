<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonComputeOptimizer/Api/Operations.cs` · 19 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ExportIdleRecommendations

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ExportIdleRecommendations(ExportIdleRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ExportIdleRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExportIdleRecommendationsOperationRequest` | `src/AmazonComputeOptimizer/Requests/Operations/ExportIdleRecommendationsOperationRequest.cs` |
| `XAmzTargetExportIdleRecommendations` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetExportIdleRecommendations.cs` |
| `ExportIdleRecommendationsError` | `src/AmazonComputeOptimizer/Errors/ExportIdleRecommendationsError.cs` |

### ExportLicenseRecommendations

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ExportLicenseRecommendations(ExportLicenseRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ExportLicenseRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExportLicenseRecommendationsOperationRequest` | `src/AmazonComputeOptimizer/Requests/Operations/ExportLicenseRecommendationsOperationRequest.cs` |
| `XAmzTargetExportLicenseRecommendations` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetExportLicenseRecommendations.cs` |
| `ExportLicenseRecommendationsError` | `src/AmazonComputeOptimizer/Errors/ExportLicenseRecommendationsError.cs` |

### ExportRdsDatabaseRecommendations

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ExportRdsDatabaseRecommendations(ExportRdsDatabaseRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ExportRdsDatabaseRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExportRdsDatabaseRecommendationsOperationRequest` | `src/AmazonComputeOptimizer/Requests/Operations/ExportRdsDatabaseRecommendationsOperationRequest.cs` |
| `XAmzTargetExportRdsDatabaseRecommendations` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetExportRdsDatabaseRecommendations.cs` |
| `ExportRdsDatabaseRecommendationsError` | `src/AmazonComputeOptimizer/Errors/ExportRdsDatabaseRecommendationsError.cs` |

### GetEnrollmentConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetEnrollmentConfiguration(GetEnrollmentConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetEnrollmentConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEnrollmentConfigurationRequest` | `src/AmazonComputeOptimizer/Requests/Operations/GetEnrollmentConfigurationRequest.cs` |
| `XAmzTargetGetEnrollmentConfiguration` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetGetEnrollmentConfiguration.cs` |
| `GetEnrollmentConfigurationError` | `src/AmazonComputeOptimizer/Errors/GetEnrollmentConfigurationError.cs` |

### GetIdleRecommendations

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetIdleRecommendations(GetIdleRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetIdleRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIdleRecommendationsOperationRequest` | `src/AmazonComputeOptimizer/Requests/Operations/GetIdleRecommendationsOperationRequest.cs` |
| `XAmzTargetGetIdleRecommendations` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetGetIdleRecommendations.cs` |
| `GetIdleRecommendationsError` | `src/AmazonComputeOptimizer/Errors/GetIdleRecommendationsError.cs` |

### GetLicenseRecommendations

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetLicenseRecommendations(GetLicenseRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetLicenseRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLicenseRecommendationsOperationRequest` | `src/AmazonComputeOptimizer/Requests/Operations/GetLicenseRecommendationsOperationRequest.cs` |
| `XAmzTargetGetLicenseRecommendations` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetGetLicenseRecommendations.cs` |
| `GetLicenseRecommendationsError` | `src/AmazonComputeOptimizer/Errors/GetLicenseRecommendationsError.cs` |

### GetRdsDatabaseRecommendationProjectedMetrics

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetRdsDatabaseRecommendationProjectedMetrics(GetRdsDatabaseRecommendationProjectedMetricsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetRdsDatabaseRecommendationProjectedMetricsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRdsDatabaseRecommendationProjectedMetricsOperationRequest` | `src/AmazonComputeOptimizer/Requests/Operations/GetRdsDatabaseRecommendationProjectedMetricsOperationRequest.cs` |
| `XAmzTargetGetRdsDatabaseRecommendationProjectedMetrics` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetGetRdsDatabaseRecommendationProjectedMetrics.cs` |
| `GetRdsDatabaseRecommendationProjectedMetricsError` | `src/AmazonComputeOptimizer/Errors/GetRdsDatabaseRecommendationProjectedMetricsError.cs` |

### GetRdsDatabaseRecommendations

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetRdsDatabaseRecommendations(GetRdsDatabaseRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetRdsDatabaseRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRdsDatabaseRecommendationsOperationRequest` | `src/AmazonComputeOptimizer/Requests/Operations/GetRdsDatabaseRecommendationsOperationRequest.cs` |
| `XAmzTargetGetRdsDatabaseRecommendations` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetGetRdsDatabaseRecommendations.cs` |
| `GetRdsDatabaseRecommendationsError` | `src/AmazonComputeOptimizer/Errors/GetRdsDatabaseRecommendationsError.cs` |

### ListAutomationEventSteps

- **Auth**: `options.Sigv4`
- **Signature**: `ListAutomationEventSteps(ListAutomationEventStepsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAutomationEventStepsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAutomationEventStepsOperationRequest` | `src/AmazonComputeOptimizer/Requests/Operations/ListAutomationEventStepsOperationRequest.cs` |
| `XAmzTargetListAutomationEventSteps` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetListAutomationEventSteps.cs` |
| `ListAutomationEventStepsError` | `src/AmazonComputeOptimizer/Errors/ListAutomationEventStepsError.cs` |

### ListAutomationEventSummaries

- **Auth**: `options.Sigv4`
- **Signature**: `ListAutomationEventSummaries(ListAutomationEventSummariesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAutomationEventSummariesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAutomationEventSummariesOperationRequest` | `src/AmazonComputeOptimizer/Requests/Operations/ListAutomationEventSummariesOperationRequest.cs` |
| `XAmzTargetListAutomationEventSummaries` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetListAutomationEventSummaries.cs` |
| `ListAutomationEventSummariesError` | `src/AmazonComputeOptimizer/Errors/ListAutomationEventSummariesError.cs` |

### ListAutomationRulePreview

- **Auth**: `options.Sigv4`
- **Signature**: `ListAutomationRulePreview(ListAutomationRulePreviewOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAutomationRulePreviewError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAutomationRulePreviewOperationRequest` | `src/AmazonComputeOptimizer/Requests/Operations/ListAutomationRulePreviewOperationRequest.cs` |
| `XAmzTargetListAutomationRulePreview` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetListAutomationRulePreview.cs` |
| `ListAutomationRulePreviewError` | `src/AmazonComputeOptimizer/Errors/ListAutomationRulePreviewError.cs` |

### ListAutomationRulePreviewSummaries

- **Auth**: `options.Sigv4`
- **Signature**: `ListAutomationRulePreviewSummaries(ListAutomationRulePreviewSummariesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAutomationRulePreviewSummariesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAutomationRulePreviewSummariesOperationRequest` | `src/AmazonComputeOptimizer/Requests/Operations/ListAutomationRulePreviewSummariesOperationRequest.cs` |
| `XAmzTargetListAutomationRulePreviewSummaries` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetListAutomationRulePreviewSummaries.cs` |
| `ListAutomationRulePreviewSummariesError` | `src/AmazonComputeOptimizer/Errors/ListAutomationRulePreviewSummariesError.cs` |

### ListRecommendedActionSummaries

- **Auth**: `options.Sigv4`
- **Signature**: `ListRecommendedActionSummaries(ListRecommendedActionSummariesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListRecommendedActionSummariesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRecommendedActionSummariesOperationRequest` | `src/AmazonComputeOptimizer/Requests/Operations/ListRecommendedActionSummariesOperationRequest.cs` |
| `XAmzTargetListRecommendedActionSummaries` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetListRecommendedActionSummaries.cs` |
| `ListRecommendedActionSummariesError` | `src/AmazonComputeOptimizer/Errors/ListRecommendedActionSummariesError.cs` |

### ListRecommendedActions

- **Auth**: `options.Sigv4`
- **Signature**: `ListRecommendedActions(ListRecommendedActionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListRecommendedActionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRecommendedActionsOperationRequest` | `src/AmazonComputeOptimizer/Requests/Operations/ListRecommendedActionsOperationRequest.cs` |
| `XAmzTargetListRecommendedActions` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetListRecommendedActions.cs` |
| `ListRecommendedActionsError` | `src/AmazonComputeOptimizer/Errors/ListRecommendedActionsError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonComputeOptimizer/Requests/Operations/ListTagsForResourceOperationRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonComputeOptimizer/Errors/ListTagsForResourceError.cs` |

### RollbackAutomationEvent

- **Auth**: `options.Sigv4`
- **Signature**: `RollbackAutomationEvent(RollbackAutomationEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RollbackAutomationEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RollbackAutomationEventOperationRequest` | `src/AmazonComputeOptimizer/Requests/Operations/RollbackAutomationEventOperationRequest.cs` |
| `XAmzTargetAwsComputeOptimizerOperationsApi` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetAwsComputeOptimizerOperationsApi.cs` |
| `RollbackAutomationEventError` | `src/AmazonComputeOptimizer/Errors/RollbackAutomationEventError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonComputeOptimizer/Requests/Operations/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonComputeOptimizer/Errors/TagResourceError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonComputeOptimizer/Requests/Operations/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonComputeOptimizer/Errors/UntagResourceError.cs` |

### UpdateEnrollmentConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEnrollmentConfiguration(UpdateEnrollmentConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateEnrollmentConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEnrollmentConfigurationOperationRequest` | `src/AmazonComputeOptimizer/Requests/Operations/UpdateEnrollmentConfigurationOperationRequest.cs` |
| `XAmzTargetUpdateEnrollmentConfiguration` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetUpdateEnrollmentConfiguration.cs` |
| `UpdateEnrollmentConfigurationError` | `src/AmazonComputeOptimizer/Errors/UpdateEnrollmentConfigurationError.cs` |

