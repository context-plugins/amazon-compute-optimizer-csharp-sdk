<!-- Generated file — do not edit; regenerated with the SDK. -->

# AwsComputeOptimizer — operations

Accessor: `client.AwsComputeOptimizer` · Source: `src/AmazonComputeOptimizer/Api/AwsComputeOptimizer.cs` · 21 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteRecommendationPreferences

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRecommendationPreferences(DeleteRecommendationPreferencesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteRecommendationPreferencesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRecommendationPreferencesOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/DeleteRecommendationPreferencesOperationRequest.cs` |
| `XAmzTargetAwsComputeOptimizerAwsComputeOptimizerApi` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetAwsComputeOptimizerAwsComputeOptimizerApi.cs` |
| `DeleteRecommendationPreferencesError` | `src/AmazonComputeOptimizer/Errors/DeleteRecommendationPreferencesError.cs` |

### DescribeRecommendationExportJobs

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRecommendationExportJobs(DescribeRecommendationExportJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeRecommendationExportJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeRecommendationExportJobsOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/DescribeRecommendationExportJobsOperationRequest.cs` |
| `XAmzTargetDescribeRecommendationExportJobs` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetDescribeRecommendationExportJobs.cs` |
| `DescribeRecommendationExportJobsError` | `src/AmazonComputeOptimizer/Errors/DescribeRecommendationExportJobsError.cs` |

### ExportAutoScalingGroupRecommendations

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ExportAutoScalingGroupRecommendations(ExportAutoScalingGroupRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ExportAutoScalingGroupRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExportAutoScalingGroupRecommendationsOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/ExportAutoScalingGroupRecommendationsOperationRequest.cs` |
| `XAmzTargetExportAutoScalingGroupRecommendations` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetExportAutoScalingGroupRecommendations.cs` |
| `ExportAutoScalingGroupRecommendationsError` | `src/AmazonComputeOptimizer/Errors/ExportAutoScalingGroupRecommendationsError.cs` |

### ExportEbsVolumeRecommendations

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ExportEbsVolumeRecommendations(ExportEbsVolumeRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ExportEbsVolumeRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExportEbsVolumeRecommendationsOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/ExportEbsVolumeRecommendationsOperationRequest.cs` |
| `XAmzTargetExportEbsVolumeRecommendations` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetExportEbsVolumeRecommendations.cs` |
| `ExportEbsVolumeRecommendationsError` | `src/AmazonComputeOptimizer/Errors/ExportEbsVolumeRecommendationsError.cs` |

### ExportEc2InstanceRecommendations

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ExportEc2InstanceRecommendations(ExportEc2InstanceRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ExportEc2InstanceRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExportEc2InstanceRecommendationsOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/ExportEc2InstanceRecommendationsOperationRequest.cs` |
| `XAmzTargetExportEc2InstanceRecommendations` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetExportEc2InstanceRecommendations.cs` |
| `ExportEc2InstanceRecommendationsError` | `src/AmazonComputeOptimizer/Errors/ExportEc2InstanceRecommendationsError.cs` |

### ExportEcsServiceRecommendations

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ExportEcsServiceRecommendations(ExportEcsServiceRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ExportEcsServiceRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExportEcsServiceRecommendationsOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/ExportEcsServiceRecommendationsOperationRequest.cs` |
| `XAmzTargetExportEcsServiceRecommendations` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetExportEcsServiceRecommendations.cs` |
| `ExportEcsServiceRecommendationsError` | `src/AmazonComputeOptimizer/Errors/ExportEcsServiceRecommendationsError.cs` |

### ExportLambdaFunctionRecommendations

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ExportLambdaFunctionRecommendations(ExportLambdaFunctionRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ExportLambdaFunctionRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExportLambdaFunctionRecommendationsOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/ExportLambdaFunctionRecommendationsOperationRequest.cs` |
| `XAmzTargetExportLambdaFunctionRecommendations` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetExportLambdaFunctionRecommendations.cs` |
| `ExportLambdaFunctionRecommendationsError` | `src/AmazonComputeOptimizer/Errors/ExportLambdaFunctionRecommendationsError.cs` |

### GetAutoScalingGroupRecommendations

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAutoScalingGroupRecommendations(GetAutoScalingGroupRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetAutoScalingGroupRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAutoScalingGroupRecommendationsOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetAutoScalingGroupRecommendationsOperationRequest.cs` |
| `XAmzTargetGetAutoScalingGroupRecommendations` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetGetAutoScalingGroupRecommendations.cs` |
| `GetAutoScalingGroupRecommendationsError` | `src/AmazonComputeOptimizer/Errors/GetAutoScalingGroupRecommendationsError.cs` |

### GetEbsVolumeRecommendations

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetEbsVolumeRecommendations(GetEbsVolumeRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetEbsVolumeRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEbsVolumeRecommendationsOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetEbsVolumeRecommendationsOperationRequest.cs` |
| `XAmzTargetGetEbsVolumeRecommendations` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetGetEbsVolumeRecommendations.cs` |
| `GetEbsVolumeRecommendationsError` | `src/AmazonComputeOptimizer/Errors/GetEbsVolumeRecommendationsError.cs` |

### GetEc2InstanceRecommendations

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetEc2InstanceRecommendations(GetEc2InstanceRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetEc2InstanceRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEc2InstanceRecommendationsOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetEc2InstanceRecommendationsOperationRequest.cs` |
| `XAmzTargetGetEc2InstanceRecommendations` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetGetEc2InstanceRecommendations.cs` |
| `GetEc2InstanceRecommendationsError` | `src/AmazonComputeOptimizer/Errors/GetEc2InstanceRecommendationsError.cs` |

### GetEc2RecommendationProjectedMetrics

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetEc2RecommendationProjectedMetrics(GetEc2RecommendationProjectedMetricsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetEc2RecommendationProjectedMetricsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEc2RecommendationProjectedMetricsOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetEc2RecommendationProjectedMetricsOperationRequest.cs` |
| `XAmzTargetGetEc2RecommendationProjectedMetrics` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetGetEc2RecommendationProjectedMetrics.cs` |
| `GetEc2RecommendationProjectedMetricsError` | `src/AmazonComputeOptimizer/Errors/GetEc2RecommendationProjectedMetricsError.cs` |

### GetEcsServiceRecommendationProjectedMetrics

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetEcsServiceRecommendationProjectedMetrics(GetEcsServiceRecommendationProjectedMetricsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetEcsServiceRecommendationProjectedMetricsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEcsServiceRecommendationProjectedMetricsOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetEcsServiceRecommendationProjectedMetricsOperationRequest.cs` |
| `XAmzTargetGetEcsServiceRecommendationProjectedMetrics` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetGetEcsServiceRecommendationProjectedMetrics.cs` |
| `GetEcsServiceRecommendationProjectedMetricsError` | `src/AmazonComputeOptimizer/Errors/GetEcsServiceRecommendationProjectedMetricsError.cs` |

### GetEcsServiceRecommendations

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetEcsServiceRecommendations(GetEcsServiceRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetEcsServiceRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEcsServiceRecommendationsOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetEcsServiceRecommendationsOperationRequest.cs` |
| `XAmzTargetGetEcsServiceRecommendations` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetGetEcsServiceRecommendations.cs` |
| `GetEcsServiceRecommendationsError` | `src/AmazonComputeOptimizer/Errors/GetEcsServiceRecommendationsError.cs` |

### GetEffectiveRecommendationPreferences

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetEffectiveRecommendationPreferences(GetEffectiveRecommendationPreferencesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetEffectiveRecommendationPreferencesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEffectiveRecommendationPreferencesOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetEffectiveRecommendationPreferencesOperationRequest.cs` |
| `XAmzTargetGetEffectiveRecommendationPreferences` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetGetEffectiveRecommendationPreferences.cs` |
| `GetEffectiveRecommendationPreferencesError` | `src/AmazonComputeOptimizer/Errors/GetEffectiveRecommendationPreferencesError.cs` |

### GetEnrollmentStatus

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetEnrollmentStatus(GetEnrollmentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetEnrollmentStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEnrollmentStatusRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetEnrollmentStatusRequest.cs` |
| `XAmzTargetGetEnrollmentStatus` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetGetEnrollmentStatus.cs` |
| `GetEnrollmentStatusError` | `src/AmazonComputeOptimizer/Errors/GetEnrollmentStatusError.cs` |

### GetEnrollmentStatusesForOrganization

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetEnrollmentStatusesForOrganization(GetEnrollmentStatusesForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetEnrollmentStatusesForOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEnrollmentStatusesForOrganizationOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetEnrollmentStatusesForOrganizationOperationRequest.cs` |
| `XAmzTargetGetEnrollmentStatusesForOrganization` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetGetEnrollmentStatusesForOrganization.cs` |
| `GetEnrollmentStatusesForOrganizationError` | `src/AmazonComputeOptimizer/Errors/GetEnrollmentStatusesForOrganizationError.cs` |

### GetLambdaFunctionRecommendations

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetLambdaFunctionRecommendations(GetLambdaFunctionRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetLambdaFunctionRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLambdaFunctionRecommendationsOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetLambdaFunctionRecommendationsOperationRequest.cs` |
| `XAmzTargetGetLambdaFunctionRecommendations` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetGetLambdaFunctionRecommendations.cs` |
| `GetLambdaFunctionRecommendationsError` | `src/AmazonComputeOptimizer/Errors/GetLambdaFunctionRecommendationsError.cs` |

### GetRecommendationPreferences

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetRecommendationPreferences(GetRecommendationPreferencesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetRecommendationPreferencesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRecommendationPreferencesOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetRecommendationPreferencesOperationRequest.cs` |
| `XAmzTargetGetRecommendationPreferences` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetGetRecommendationPreferences.cs` |
| `GetRecommendationPreferencesError` | `src/AmazonComputeOptimizer/Errors/GetRecommendationPreferencesError.cs` |

### GetRecommendationSummaries

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetRecommendationSummaries(GetRecommendationSummariesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetRecommendationSummariesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRecommendationSummariesOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetRecommendationSummariesOperationRequest.cs` |
| `XAmzTargetGetRecommendationSummaries` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetGetRecommendationSummaries.cs` |
| `GetRecommendationSummariesError` | `src/AmazonComputeOptimizer/Errors/GetRecommendationSummariesError.cs` |

### PutRecommendationPreferences

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutRecommendationPreferences(PutRecommendationPreferencesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutRecommendationPreferencesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutRecommendationPreferencesOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/PutRecommendationPreferencesOperationRequest.cs` |
| `XAmzTargetPutRecommendationPreferences` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetPutRecommendationPreferences.cs` |
| `PutRecommendationPreferencesError` | `src/AmazonComputeOptimizer/Errors/PutRecommendationPreferencesError.cs` |

### UpdateEnrollmentStatus

- **Server group**: `DefaultAwsComputeOptimizerAwsComputeOptimizerApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEnrollmentStatus(UpdateEnrollmentStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateEnrollmentStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEnrollmentStatusOperationRequest` | `src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/UpdateEnrollmentStatusOperationRequest.cs` |
| `XAmzTargetUpdateEnrollmentStatus` | `src/AmazonComputeOptimizer/Models/Enums/XAmzTargetUpdateEnrollmentStatus.cs` |
| `UpdateEnrollmentStatusError` | `src/AmazonComputeOptimizer/Errors/UpdateEnrollmentStatusError.cs` |

