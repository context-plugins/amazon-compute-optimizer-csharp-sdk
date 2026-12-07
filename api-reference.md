# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonComputeOptimizerClient](src/AmazonComputeOptimizer/AmazonComputeOptimizerClient.cs)

## Account

> Source: [Account](src/AmazonComputeOptimizer/Api/Account.cs)

<details>
<summary><code>Task AssociateAccounts(AssociateAccountsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates one or more member accounts with your organization's management account, enabling centralized implementation of optimization actions across those accounts. Once associated, the management account (or a delegated administrator) can apply recommended actions to the member account. When you associate a member account, its organization rule mode is automatically set to "Any allowed," which permits the management account to create Automation rules that automatically apply actions to that account. If the member account has not previously enabled the Automation feature, the association process automatically enables it. Only the management account or a delegated administrator can perform this action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Account.AssociateAccounts(new AssociateAccountsOperationRequest
    {
        XAmzTarget = XAmzTarget.ComputeOptimizerAutomationServiceAssociateAccounts,
    });
}
catch (ApiException<AssociateAccountsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateAccountsOperationRequest](src/AmazonComputeOptimizer/Requests/Account/AssociateAccountsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[AssociateAccountsError](src/AmazonComputeOptimizer/Errors/AssociateAccountsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisassociateAccounts(DisassociateAccountsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates member accounts from your organization's management account, removing centralized automation capabilities. Once disassociated, organization rules no longer apply to the member account, and the management account (or delegated administrator) cannot create Automation rules for that account. Only the management account or a delegated administrator can perform this action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Account.DisassociateAccounts(new DisassociateAccountsOperationRequest
    {
        XAmzTarget = XAmzTargetDisassociateAccounts.ComputeOptimizerAutomationServiceDisassociateAccounts,
    });
}
catch (ApiException<DisassociateAccountsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateAccountsOperationRequest](src/AmazonComputeOptimizer/Requests/Account/DisassociateAccountsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[DisassociateAccountsError](src/AmazonComputeOptimizer/Errors/DisassociateAccountsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAccounts(ListAccountsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the accounts in your organization that are enrolled in Compute Optimizer and whether they have enabled Automation. Only the management account or a delegated administrator can perform this action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Account.ListAccounts(new ListAccountsOperationRequest
    {
        XAmzTarget = XAmzTargetListAccounts.ComputeOptimizerAutomationServiceListAccounts,
    });
}
catch (ApiException<ListAccountsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccountsOperationRequest](src/AmazonComputeOptimizer/Requests/Account/ListAccountsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[ListAccountsError](src/AmazonComputeOptimizer/Errors/ListAccountsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AutomationEventApi

> Source: [AutomationEventApi](src/AmazonComputeOptimizer/Api/AutomationEventApi.cs)

<details>
<summary><code>Task GetAutomationEvent(GetAutomationEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about a specific automation event.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AutomationEventApi.GetAutomationEvent(new GetAutomationEventOperationRequest
    {
        XAmzTarget = XAmzTargetAwsComputeOptimizerAutomationEventApi.ComputeOptimizerAutomationServiceGetAutomationEvent,
    });
}
catch (ApiException<GetAutomationEventError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAutomationEventOperationRequest](src/AmazonComputeOptimizer/Requests/AutomationEventApi/GetAutomationEventOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[GetAutomationEventError](src/AmazonComputeOptimizer/Errors/GetAutomationEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAutomationEvents(ListAutomationEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists automation events based on specified filters. You can retrieve events that were created within the past year.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AutomationEventApi.ListAutomationEvents(new ListAutomationEventsOperationRequest
    {
        XAmzTarget = XAmzTargetListAutomationEvents.ComputeOptimizerAutomationServiceListAutomationEvents,
    });
}
catch (ApiException<ListAutomationEventsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAutomationEventsOperationRequest](src/AmazonComputeOptimizer/Requests/AutomationEventApi/ListAutomationEventsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[ListAutomationEventsError](src/AmazonComputeOptimizer/Errors/ListAutomationEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartAutomationEvent(StartAutomationEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Initiates a one-time, on-demand automation for the specified recommended action. Management accounts and delegated administrators can only initiate recommended actions for associated member accounts. You can associate a member account using AssociateAccounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AutomationEventApi.StartAutomationEvent(new StartAutomationEventOperationRequest
    {
        XAmzTarget = XAmzTargetStartAutomationEvent.ComputeOptimizerAutomationServiceStartAutomationEvent,
    });
}
catch (ApiException<StartAutomationEventError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartAutomationEventOperationRequest](src/AmazonComputeOptimizer/Requests/AutomationEventApi/StartAutomationEventOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[StartAutomationEventError](src/AmazonComputeOptimizer/Errors/StartAutomationEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AutomationRuleApi

> Source: [AutomationRuleApi](src/AmazonComputeOptimizer/Api/AutomationRuleApi.cs)

<details>
<summary><code>Task CreateAutomationRule(CreateAutomationRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new automation rule to apply recommended actions to resources based on specified criteria.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AutomationRuleApi.CreateAutomationRule(new CreateAutomationRuleOperationRequest
    {
        XAmzTarget = XAmzTargetAwsComputeOptimizerAutomationRuleApi.ComputeOptimizerAutomationServiceCreateAutomationRule,
    });
}
catch (ApiException<CreateAutomationRuleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAutomationRuleOperationRequest](src/AmazonComputeOptimizer/Requests/AutomationRuleApi/CreateAutomationRuleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[CreateAutomationRuleError](src/AmazonComputeOptimizer/Errors/CreateAutomationRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteAutomationRule(DeleteAutomationRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing automation rule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AutomationRuleApi.DeleteAutomationRule(new DeleteAutomationRuleOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteAutomationRule.ComputeOptimizerAutomationServiceDeleteAutomationRule,
    });
}
catch (ApiException<DeleteAutomationRuleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAutomationRuleOperationRequest](src/AmazonComputeOptimizer/Requests/AutomationRuleApi/DeleteAutomationRuleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[DeleteAutomationRuleError](src/AmazonComputeOptimizer/Errors/DeleteAutomationRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetAutomationRule(GetAutomationRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about a specific automation rule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AutomationRuleApi.GetAutomationRule(new GetAutomationRuleOperationRequest
    {
        XAmzTarget = XAmzTargetGetAutomationRule.ComputeOptimizerAutomationServiceGetAutomationRule,
    });
}
catch (ApiException<GetAutomationRuleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAutomationRuleOperationRequest](src/AmazonComputeOptimizer/Requests/AutomationRuleApi/GetAutomationRuleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[GetAutomationRuleError](src/AmazonComputeOptimizer/Errors/GetAutomationRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAutomationRules(ListAutomationRulesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the automation rules that match specified filters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AutomationRuleApi.ListAutomationRules(new ListAutomationRulesOperationRequest
    {
        XAmzTarget = XAmzTargetListAutomationRules.ComputeOptimizerAutomationServiceListAutomationRules,
    });
}
catch (ApiException<ListAutomationRulesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAutomationRulesOperationRequest](src/AmazonComputeOptimizer/Requests/AutomationRuleApi/ListAutomationRulesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[ListAutomationRulesError](src/AmazonComputeOptimizer/Errors/ListAutomationRulesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateAutomationRule(UpdateAutomationRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing automation rule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AutomationRuleApi.UpdateAutomationRule(new UpdateAutomationRuleOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateAutomationRule.ComputeOptimizerAutomationServiceUpdateAutomationRule,
    });
}
catch (ApiException<UpdateAutomationRuleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAutomationRuleOperationRequest](src/AmazonComputeOptimizer/Requests/AutomationRuleApi/UpdateAutomationRuleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[UpdateAutomationRuleError](src/AmazonComputeOptimizer/Errors/UpdateAutomationRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AwsComputeOptimizer

> Source: [AwsComputeOptimizer](src/AmazonComputeOptimizer/Api/AwsComputeOptimizer.cs)

<details>
<summary><code>Task DeleteRecommendationPreferences(DeleteRecommendationPreferencesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a recommendation preference, such as enhanced infrastructure metrics. For more information, see Activating enhanced infrastructure metrics in the Compute Optimizer User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.DeleteRecommendationPreferences(new DeleteRecommendationPreferencesOperationRequest
    {
        XAmzTarget = XAmzTargetAwsComputeOptimizerAwsComputeOptimizerApi.ComputeOptimizerServiceDeleteRecommendationPreferences,
    });
}
catch (ApiException<DeleteRecommendationPreferencesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRecommendationPreferencesOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/DeleteRecommendationPreferencesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[DeleteRecommendationPreferencesError](src/AmazonComputeOptimizer/Errors/DeleteRecommendationPreferencesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeRecommendationExportJobs(DescribeRecommendationExportJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes recommendation export jobs created in the last seven days. Use the ExportAutoScalingGroupRecommendations or ExportEC2InstanceRecommendations actions to request an export of your recommendations. Then use the DescribeRecommendationExportJobs action to view your export jobs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.DescribeRecommendationExportJobs(
        new DescribeRecommendationExportJobsOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeRecommendationExportJobs.ComputeOptimizerServiceDescribeRecommendationExportJobs,
        });
}
catch (ApiException<DescribeRecommendationExportJobsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeRecommendationExportJobsOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/DescribeRecommendationExportJobsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[DescribeRecommendationExportJobsError](src/AmazonComputeOptimizer/Errors/DescribeRecommendationExportJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExportAutoScalingGroupRecommendations(ExportAutoScalingGroupRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Exports optimization recommendations for Auto Scaling groups. Recommendations are exported in a comma-separated values (.csv) file, and its metadata in a JavaScript Object Notation (JSON) (.json) file, to an existing Amazon Simple Storage Service (Amazon S3) bucket that you specify. For more information, see Exporting Recommendations in the Compute Optimizer User Guide. You can have only one Auto Scaling group export job in progress per Amazon Web Services Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.ExportAutoScalingGroupRecommendations(
        new ExportAutoScalingGroupRecommendationsOperationRequest
        {
            XAmzTarget = XAmzTargetExportAutoScalingGroupRecommendations.ComputeOptimizerServiceExportAutoScalingGroupRecommendations,
        });
}
catch (ApiException<ExportAutoScalingGroupRecommendationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExportAutoScalingGroupRecommendationsOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/ExportAutoScalingGroupRecommendationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[ExportAutoScalingGroupRecommendationsError](src/AmazonComputeOptimizer/Errors/ExportAutoScalingGroupRecommendationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExportEbsVolumeRecommendations(ExportEbsVolumeRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Exports optimization recommendations for Amazon EBS volumes. Recommendations are exported in a comma-separated values (.csv) file, and its metadata in a JavaScript Object Notation (JSON) (.json) file, to an existing Amazon Simple Storage Service (Amazon S3) bucket that you specify. For more information, see Exporting Recommendations in the Compute Optimizer User Guide. You can have only one Amazon EBS volume export job in progress per Amazon Web Services Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.ExportEbsVolumeRecommendations(new ExportEbsVolumeRecommendationsOperationRequest
    {
        XAmzTarget = XAmzTargetExportEbsVolumeRecommendations.ComputeOptimizerServiceExportEbsVolumeRecommendations,
    });
}
catch (ApiException<ExportEbsVolumeRecommendationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExportEbsVolumeRecommendationsOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/ExportEbsVolumeRecommendationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[ExportEbsVolumeRecommendationsError](src/AmazonComputeOptimizer/Errors/ExportEbsVolumeRecommendationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExportEc2InstanceRecommendations(ExportEc2InstanceRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Exports optimization recommendations for Amazon EC2 instances. Recommendations are exported in a comma-separated values (.csv) file, and its metadata in a JavaScript Object Notation (JSON) (.json) file, to an existing Amazon Simple Storage Service (Amazon S3) bucket that you specify. For more information, see Exporting Recommendations in the Compute Optimizer User Guide. You can have only one Amazon EC2 instance export job in progress per Amazon Web Services Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.ExportEc2InstanceRecommendations(
        new ExportEc2InstanceRecommendationsOperationRequest
        {
            XAmzTarget = XAmzTargetExportEc2InstanceRecommendations.ComputeOptimizerServiceExportEc2InstanceRecommendations,
        });
}
catch (ApiException<ExportEc2InstanceRecommendationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExportEc2InstanceRecommendationsOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/ExportEc2InstanceRecommendationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[ExportEc2InstanceRecommendationsError](src/AmazonComputeOptimizer/Errors/ExportEc2InstanceRecommendationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExportEcsServiceRecommendations(ExportEcsServiceRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Exports optimization recommendations for Amazon ECS services on Fargate. Recommendations are exported in a CSV file, and its metadata in a JSON file, to an existing Amazon Simple Storage Service (Amazon S3) bucket that you specify. For more information, see Exporting Recommendations in the Compute Optimizer User Guide. You can only have one Amazon ECS service export job in progress per Amazon Web Services Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.ExportEcsServiceRecommendations(new ExportEcsServiceRecommendationsOperationRequest
    {
        XAmzTarget = XAmzTargetExportEcsServiceRecommendations.ComputeOptimizerServiceExportEcsServiceRecommendations,
    });
}
catch (ApiException<ExportEcsServiceRecommendationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExportEcsServiceRecommendationsOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/ExportEcsServiceRecommendationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[ExportEcsServiceRecommendationsError](src/AmazonComputeOptimizer/Errors/ExportEcsServiceRecommendationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExportLambdaFunctionRecommendations(ExportLambdaFunctionRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Exports optimization recommendations for Lambda functions. Recommendations are exported in a comma-separated values (.csv) file, and its metadata in a JavaScript Object Notation (JSON) (.json) file, to an existing Amazon Simple Storage Service (Amazon S3) bucket that you specify. For more information, see Exporting Recommendations in the Compute Optimizer User Guide. You can have only one Lambda function export job in progress per Amazon Web Services Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.ExportLambdaFunctionRecommendations(
        new ExportLambdaFunctionRecommendationsOperationRequest
        {
            XAmzTarget = XAmzTargetExportLambdaFunctionRecommendations.ComputeOptimizerServiceExportLambdaFunctionRecommendations,
        });
}
catch (ApiException<ExportLambdaFunctionRecommendationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExportLambdaFunctionRecommendationsOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/ExportLambdaFunctionRecommendationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[ExportLambdaFunctionRecommendationsError](src/AmazonComputeOptimizer/Errors/ExportLambdaFunctionRecommendationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetAutoScalingGroupRecommendations(GetAutoScalingGroupRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns Auto Scaling group recommendations. Compute Optimizer generates recommendations for Amazon EC2 Auto Scaling groups that meet a specific set of requirements. For more information, see the Supported resources and requirements in the Compute Optimizer User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.GetAutoScalingGroupRecommendations(
        new GetAutoScalingGroupRecommendationsOperationRequest
        {
            XAmzTarget = XAmzTargetGetAutoScalingGroupRecommendations.ComputeOptimizerServiceGetAutoScalingGroupRecommendations,
        });
}
catch (ApiException<GetAutoScalingGroupRecommendationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAutoScalingGroupRecommendationsOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetAutoScalingGroupRecommendationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[GetAutoScalingGroupRecommendationsError](src/AmazonComputeOptimizer/Errors/GetAutoScalingGroupRecommendationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetEbsVolumeRecommendations(GetEbsVolumeRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns Amazon Elastic Block Store (Amazon EBS) volume recommendations. Compute Optimizer generates recommendations for Amazon EBS volumes that meet a specific set of requirements. For more information, see the Supported resources and requirements in the Compute Optimizer User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.GetEbsVolumeRecommendations(new GetEbsVolumeRecommendationsOperationRequest
    {
        XAmzTarget = XAmzTargetGetEbsVolumeRecommendations.ComputeOptimizerServiceGetEbsVolumeRecommendations,
    });
}
catch (ApiException<GetEbsVolumeRecommendationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEbsVolumeRecommendationsOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetEbsVolumeRecommendationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[GetEbsVolumeRecommendationsError](src/AmazonComputeOptimizer/Errors/GetEbsVolumeRecommendationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetEc2InstanceRecommendations(GetEc2InstanceRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns Amazon EC2 instance recommendations. Compute Optimizer generates recommendations for Amazon Elastic Compute Cloud (Amazon EC2) instances that meet a specific set of requirements. For more information, see the Supported resources and requirements in the Compute Optimizer User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.GetEc2InstanceRecommendations(new GetEc2InstanceRecommendationsOperationRequest
    {
        XAmzTarget = XAmzTargetGetEc2InstanceRecommendations.ComputeOptimizerServiceGetEc2InstanceRecommendations,
    });
}
catch (ApiException<GetEc2InstanceRecommendationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEc2InstanceRecommendationsOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetEc2InstanceRecommendationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[GetEc2InstanceRecommendationsError](src/AmazonComputeOptimizer/Errors/GetEc2InstanceRecommendationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetEc2RecommendationProjectedMetrics(GetEc2RecommendationProjectedMetricsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the projected utilization metrics of Amazon EC2 instance recommendations. The Cpu and Memory metrics are the only projected utilization metrics returned when you run this action. Additionally, the Memory metric is returned only for resources that have the unified CloudWatch agent installed on them. For more information, see Enabling Memory Utilization with the CloudWatch Agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.GetEc2RecommendationProjectedMetrics(
        new GetEc2RecommendationProjectedMetricsOperationRequest
        {
            XAmzTarget = XAmzTargetGetEc2RecommendationProjectedMetrics.ComputeOptimizerServiceGetEc2RecommendationProjectedMetrics,
        });
}
catch (ApiException<GetEc2RecommendationProjectedMetricsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEc2RecommendationProjectedMetricsOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetEc2RecommendationProjectedMetricsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[GetEc2RecommendationProjectedMetricsError](src/AmazonComputeOptimizer/Errors/GetEc2RecommendationProjectedMetricsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetEcsServiceRecommendationProjectedMetrics(GetEcsServiceRecommendationProjectedMetricsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the projected metrics of Amazon ECS service recommendations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.GetEcsServiceRecommendationProjectedMetrics(
        new GetEcsServiceRecommendationProjectedMetricsOperationRequest
        {
            XAmzTarget = XAmzTargetGetEcsServiceRecommendationProjectedMetrics.ComputeOptimizerServiceGetEcsServiceRecommendationProjectedMetrics,
        });
}
catch (ApiException<GetEcsServiceRecommendationProjectedMetricsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEcsServiceRecommendationProjectedMetricsOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetEcsServiceRecommendationProjectedMetricsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[GetEcsServiceRecommendationProjectedMetricsError](src/AmazonComputeOptimizer/Errors/GetEcsServiceRecommendationProjectedMetricsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetEcsServiceRecommendations(GetEcsServiceRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns Amazon ECS service recommendations. Compute Optimizer generates recommendations for Amazon ECS services on Fargate that meet a specific set of requirements. For more information, see the Supported resources and requirements in the Compute Optimizer User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.GetEcsServiceRecommendations(new GetEcsServiceRecommendationsOperationRequest
    {
        XAmzTarget = XAmzTargetGetEcsServiceRecommendations.ComputeOptimizerServiceGetEcsServiceRecommendations,
    });
}
catch (ApiException<GetEcsServiceRecommendationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEcsServiceRecommendationsOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetEcsServiceRecommendationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[GetEcsServiceRecommendationsError](src/AmazonComputeOptimizer/Errors/GetEcsServiceRecommendationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetEffectiveRecommendationPreferences(GetEffectiveRecommendationPreferencesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the recommendation preferences that are in effect for a given resource, such as enhanced infrastructure metrics. Considers all applicable preferences that you might have set at the resource, account, and organization level. When you create a recommendation preference, you can set its status to Active or Inactive. Use this action to view the recommendation preferences that are in effect, or Active.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.GetEffectiveRecommendationPreferences(
        new GetEffectiveRecommendationPreferencesOperationRequest
        {
            XAmzTarget = XAmzTargetGetEffectiveRecommendationPreferences.ComputeOptimizerServiceGetEffectiveRecommendationPreferences,
        });
}
catch (ApiException<GetEffectiveRecommendationPreferencesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEffectiveRecommendationPreferencesOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetEffectiveRecommendationPreferencesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[GetEffectiveRecommendationPreferencesError](src/AmazonComputeOptimizer/Errors/GetEffectiveRecommendationPreferencesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetEnrollmentStatus(GetEnrollmentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the enrollment (opt in) status of an account to the Compute Optimizer service. If the account is the management account of an organization, this action also confirms the enrollment status of member accounts of the organization. Use the GetEnrollmentStatusesForOrganization action to get detailed information about the enrollment status of member accounts of an organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.GetEnrollmentStatus(new GetEnrollmentStatusRequest
    {
        XAmzTarget = XAmzTargetGetEnrollmentStatus.ComputeOptimizerServiceGetEnrollmentStatus,
    });
}
catch (ApiException<GetEnrollmentStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEnrollmentStatusRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetEnrollmentStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[GetEnrollmentStatusError](src/AmazonComputeOptimizer/Errors/GetEnrollmentStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetEnrollmentStatusesForOrganization(GetEnrollmentStatusesForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the Compute Optimizer enrollment (opt-in) status of organization member accounts, if your account is an organization management account. To get the enrollment status of standalone accounts, use the GetEnrollmentStatus action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.GetEnrollmentStatusesForOrganization(
        new GetEnrollmentStatusesForOrganizationOperationRequest
        {
            XAmzTarget = XAmzTargetGetEnrollmentStatusesForOrganization.ComputeOptimizerServiceGetEnrollmentStatusesForOrganization,
        });
}
catch (ApiException<GetEnrollmentStatusesForOrganizationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEnrollmentStatusesForOrganizationOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetEnrollmentStatusesForOrganizationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[GetEnrollmentStatusesForOrganizationError](src/AmazonComputeOptimizer/Errors/GetEnrollmentStatusesForOrganizationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetLambdaFunctionRecommendations(GetLambdaFunctionRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns Lambda function recommendations. Compute Optimizer generates recommendations for functions that meet a specific set of requirements. For more information, see the Supported resources and requirements in the Compute Optimizer User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.GetLambdaFunctionRecommendations(
        new GetLambdaFunctionRecommendationsOperationRequest
        {
            XAmzTarget = XAmzTargetGetLambdaFunctionRecommendations.ComputeOptimizerServiceGetLambdaFunctionRecommendations,
        });
}
catch (ApiException<GetLambdaFunctionRecommendationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLambdaFunctionRecommendationsOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetLambdaFunctionRecommendationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[GetLambdaFunctionRecommendationsError](src/AmazonComputeOptimizer/Errors/GetLambdaFunctionRecommendationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetRecommendationPreferences(GetRecommendationPreferencesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns existing recommendation preferences, such as enhanced infrastructure metrics. Use the scope parameter to specify which preferences to return. You can specify to return preferences for an organization, a specific account ID, or a specific EC2 instance or Auto Scaling group Amazon Resource Name (ARN). For more information, see Activating enhanced infrastructure metrics in the Compute Optimizer User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.GetRecommendationPreferences(new GetRecommendationPreferencesOperationRequest
    {
        XAmzTarget = XAmzTargetGetRecommendationPreferences.ComputeOptimizerServiceGetRecommendationPreferences,
    });
}
catch (ApiException<GetRecommendationPreferencesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRecommendationPreferencesOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetRecommendationPreferencesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[GetRecommendationPreferencesError](src/AmazonComputeOptimizer/Errors/GetRecommendationPreferencesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetRecommendationSummaries(GetRecommendationSummariesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the optimization findings for an account. It returns the number of: Amazon EC2 instances in an account that are Underprovisioned, Overprovisioned, or Optimized. EC2Auto Scaling groups in an account that are NotOptimized, or Optimized. Amazon EBS volumes in an account that are NotOptimized, or Optimized. Lambda functions in an account that are NotOptimized, or Optimized. Amazon ECS services in an account that are Underprovisioned, Overprovisioned, or Optimized. Commercial software licenses in an account that are InsufficientMetrics, NotOptimized or Optimized. Amazon Aurora and Amazon RDS databases in an account that are Underprovisioned, Overprovisioned, Optimized, or NotOptimized.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.GetRecommendationSummaries(new GetRecommendationSummariesOperationRequest
    {
        XAmzTarget = XAmzTargetGetRecommendationSummaries.ComputeOptimizerServiceGetRecommendationSummaries,
    });
}
catch (ApiException<GetRecommendationSummariesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRecommendationSummariesOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/GetRecommendationSummariesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[GetRecommendationSummariesError](src/AmazonComputeOptimizer/Errors/GetRecommendationSummariesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutRecommendationPreferences(PutRecommendationPreferencesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new recommendation preference or updates an existing recommendation preference, such as enhanced infrastructure metrics. For more information, see Activating enhanced infrastructure metrics in the Compute Optimizer User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.PutRecommendationPreferences(new PutRecommendationPreferencesOperationRequest
    {
        XAmzTarget = XAmzTargetPutRecommendationPreferences.ComputeOptimizerServicePutRecommendationPreferences,
    });
}
catch (ApiException<PutRecommendationPreferencesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutRecommendationPreferencesOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/PutRecommendationPreferencesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[PutRecommendationPreferencesError](src/AmazonComputeOptimizer/Errors/PutRecommendationPreferencesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateEnrollmentStatus(UpdateEnrollmentStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the enrollment (opt in and opt out) status of an account to the Compute Optimizer service. If the account is a management account of an organization, this action can also be used to enroll member accounts of the organization. You must have the appropriate permissions to opt in to Compute Optimizer, to view its recommendations, and to opt out. For more information, see Controlling access with Amazon Web Services Identity and Access Management in the Compute Optimizer User Guide. When you opt in, Compute Optimizer automatically creates a service-linked role in your account to access its data. For more information, see Using Service-Linked Roles for Compute Optimizer in the Compute Optimizer User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsComputeOptimizer.UpdateEnrollmentStatus(new UpdateEnrollmentStatusOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateEnrollmentStatus.ComputeOptimizerServiceUpdateEnrollmentStatus,
    });
}
catch (ApiException<UpdateEnrollmentStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEnrollmentStatusOperationRequest](src/AmazonComputeOptimizer/Requests/AwsComputeOptimizer/UpdateEnrollmentStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[UpdateEnrollmentStatusError](src/AmazonComputeOptimizer/Errors/UpdateEnrollmentStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonComputeOptimizer/Api/Operations.cs)

<details>
<summary><code>Task ExportIdleRecommendations(ExportIdleRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Export optimization recommendations for your idle resources. Recommendations are exported in a comma-separated values (CSV) file, and its metadata in a JavaScript Object Notation (JSON) file, to an existing Amazon Simple Storage Service (Amazon S3) bucket that you specify. For more information, see Exporting Recommendations in the Compute Optimizer User Guide. You can have only one idle resource export job in progress per Amazon Web Services Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ExportIdleRecommendations(new ExportIdleRecommendationsOperationRequest
    {
        XAmzTarget = XAmzTargetExportIdleRecommendations.ComputeOptimizerServiceExportIdleRecommendations,
    });
}
catch (ApiException<ExportIdleRecommendationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExportIdleRecommendationsOperationRequest](src/AmazonComputeOptimizer/Requests/Operations/ExportIdleRecommendationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[ExportIdleRecommendationsError](src/AmazonComputeOptimizer/Errors/ExportIdleRecommendationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExportLicenseRecommendations(ExportLicenseRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Export optimization recommendations for your licenses. Recommendations are exported in a comma-separated values (CSV) file, and its metadata in a JavaScript Object Notation (JSON) file, to an existing Amazon Simple Storage Service (Amazon S3) bucket that you specify. For more information, see Exporting Recommendations in the Compute Optimizer User Guide. You can have only one license export job in progress per Amazon Web Services Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ExportLicenseRecommendations(new ExportLicenseRecommendationsOperationRequest
    {
        XAmzTarget = XAmzTargetExportLicenseRecommendations.ComputeOptimizerServiceExportLicenseRecommendations,
    });
}
catch (ApiException<ExportLicenseRecommendationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExportLicenseRecommendationsOperationRequest](src/AmazonComputeOptimizer/Requests/Operations/ExportLicenseRecommendationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[ExportLicenseRecommendationsError](src/AmazonComputeOptimizer/Errors/ExportLicenseRecommendationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExportRdsDatabaseRecommendations(ExportRdsDatabaseRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Export optimization recommendations for your Amazon Aurora and Amazon Relational Database Service (Amazon RDS) databases. Recommendations are exported in a comma-separated values (CSV) file, and its metadata in a JavaScript Object Notation (JSON) file, to an existing Amazon Simple Storage Service (Amazon S3) bucket that you specify. For more information, see Exporting Recommendations in the Compute Optimizer User Guide. You can have only one Amazon Aurora or RDS export job in progress per Amazon Web Services Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ExportRdsDatabaseRecommendations(new ExportRdsDatabaseRecommendationsOperationRequest
    {
        XAmzTarget = XAmzTargetExportRdsDatabaseRecommendations.ComputeOptimizerServiceExportRdsDatabaseRecommendations,
    });
}
catch (ApiException<ExportRdsDatabaseRecommendationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExportRdsDatabaseRecommendationsOperationRequest](src/AmazonComputeOptimizer/Requests/Operations/ExportRdsDatabaseRecommendationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[ExportRdsDatabaseRecommendationsError](src/AmazonComputeOptimizer/Errors/ExportRdsDatabaseRecommendationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetEnrollmentConfiguration(GetEnrollmentConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the current enrollment configuration for Compute Optimizer Automation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetEnrollmentConfiguration(new GetEnrollmentConfigurationRequest
    {
        XAmzTarget = XAmzTargetGetEnrollmentConfiguration.ComputeOptimizerAutomationServiceGetEnrollmentConfiguration,
    });
}
catch (ApiException<GetEnrollmentConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEnrollmentConfigurationRequest](src/AmazonComputeOptimizer/Requests/Operations/GetEnrollmentConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[GetEnrollmentConfigurationError](src/AmazonComputeOptimizer/Errors/GetEnrollmentConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetIdleRecommendations(GetIdleRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns idle resource recommendations. Compute Optimizer generates recommendations for idle resources that meet a specific set of requirements. For more information, see Resource requirements in the Compute Optimizer User Guide

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetIdleRecommendations(new GetIdleRecommendationsOperationRequest
    {
        XAmzTarget = XAmzTargetGetIdleRecommendations.ComputeOptimizerServiceGetIdleRecommendations,
    });
}
catch (ApiException<GetIdleRecommendationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIdleRecommendationsOperationRequest](src/AmazonComputeOptimizer/Requests/Operations/GetIdleRecommendationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[GetIdleRecommendationsError](src/AmazonComputeOptimizer/Errors/GetIdleRecommendationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetLicenseRecommendations(GetLicenseRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns license recommendations for Amazon EC2 instances that run on a specific license. Compute Optimizer generates recommendations for licenses that meet a specific set of requirements. For more information, see the Supported resources and requirements in the Compute Optimizer User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetLicenseRecommendations(new GetLicenseRecommendationsOperationRequest
    {
        XAmzTarget = XAmzTargetGetLicenseRecommendations.ComputeOptimizerServiceGetLicenseRecommendations,
    });
}
catch (ApiException<GetLicenseRecommendationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLicenseRecommendationsOperationRequest](src/AmazonComputeOptimizer/Requests/Operations/GetLicenseRecommendationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[GetLicenseRecommendationsError](src/AmazonComputeOptimizer/Errors/GetLicenseRecommendationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetRdsDatabaseRecommendationProjectedMetrics(GetRdsDatabaseRecommendationProjectedMetricsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the projected metrics of Aurora and RDS database recommendations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetRdsDatabaseRecommendationProjectedMetrics(
        new GetRdsDatabaseRecommendationProjectedMetricsOperationRequest
        {
            XAmzTarget = XAmzTargetGetRdsDatabaseRecommendationProjectedMetrics.ComputeOptimizerServiceGetRdsDatabaseRecommendationProjectedMetrics,
        });
}
catch (ApiException<GetRdsDatabaseRecommendationProjectedMetricsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRdsDatabaseRecommendationProjectedMetricsOperationRequest](src/AmazonComputeOptimizer/Requests/Operations/GetRdsDatabaseRecommendationProjectedMetricsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[GetRdsDatabaseRecommendationProjectedMetricsError](src/AmazonComputeOptimizer/Errors/GetRdsDatabaseRecommendationProjectedMetricsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetRdsDatabaseRecommendations(GetRdsDatabaseRecommendationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns Amazon Aurora and RDS database recommendations. Compute Optimizer generates recommendations for Amazon Aurora and RDS databases that meet a specific set of requirements. For more information, see the Supported resources and requirements in the Compute Optimizer User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetRdsDatabaseRecommendations(new GetRdsDatabaseRecommendationsOperationRequest
    {
        XAmzTarget = XAmzTargetGetRdsDatabaseRecommendations.ComputeOptimizerServiceGetRdsDatabaseRecommendations,
    });
}
catch (ApiException<GetRdsDatabaseRecommendationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRdsDatabaseRecommendationsOperationRequest](src/AmazonComputeOptimizer/Requests/Operations/GetRdsDatabaseRecommendationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[GetRdsDatabaseRecommendationsError](src/AmazonComputeOptimizer/Errors/GetRdsDatabaseRecommendationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAutomationEventSteps(ListAutomationEventStepsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the steps for a specific automation event. You can only list steps for events created within the past year.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListAutomationEventSteps(new ListAutomationEventStepsOperationRequest
    {
        XAmzTarget = XAmzTargetListAutomationEventSteps.ComputeOptimizerAutomationServiceListAutomationEventSteps,
    });
}
catch (ApiException<ListAutomationEventStepsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAutomationEventStepsOperationRequest](src/AmazonComputeOptimizer/Requests/Operations/ListAutomationEventStepsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[ListAutomationEventStepsError](src/AmazonComputeOptimizer/Errors/ListAutomationEventStepsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAutomationEventSummaries(ListAutomationEventSummariesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides a summary of automation events based on specified filters. Only events created within the past year will be included in the summary.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListAutomationEventSummaries(new ListAutomationEventSummariesOperationRequest
    {
        XAmzTarget = XAmzTargetListAutomationEventSummaries.ComputeOptimizerAutomationServiceListAutomationEventSummaries,
    });
}
catch (ApiException<ListAutomationEventSummariesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAutomationEventSummariesOperationRequest](src/AmazonComputeOptimizer/Requests/Operations/ListAutomationEventSummariesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[ListAutomationEventSummariesError](src/AmazonComputeOptimizer/Errors/ListAutomationEventSummariesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAutomationRulePreview(ListAutomationRulePreviewOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a preview of the recommended actions that match your Automation rule's configuration and criteria.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListAutomationRulePreview(new ListAutomationRulePreviewOperationRequest
    {
        XAmzTarget = XAmzTargetListAutomationRulePreview.ComputeOptimizerAutomationServiceListAutomationRulePreview,
    });
}
catch (ApiException<ListAutomationRulePreviewError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAutomationRulePreviewOperationRequest](src/AmazonComputeOptimizer/Requests/Operations/ListAutomationRulePreviewOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[ListAutomationRulePreviewError](src/AmazonComputeOptimizer/Errors/ListAutomationRulePreviewError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAutomationRulePreviewSummaries(ListAutomationRulePreviewSummariesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a summary of the recommended actions that match your rule preview configuration and criteria.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListAutomationRulePreviewSummaries(new ListAutomationRulePreviewSummariesOperationRequest
    {
        XAmzTarget = XAmzTargetListAutomationRulePreviewSummaries.ComputeOptimizerAutomationServiceListAutomationRulePreviewSummaries,
    });
}
catch (ApiException<ListAutomationRulePreviewSummariesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAutomationRulePreviewSummariesOperationRequest](src/AmazonComputeOptimizer/Requests/Operations/ListAutomationRulePreviewSummariesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[ListAutomationRulePreviewSummariesError](src/AmazonComputeOptimizer/Errors/ListAutomationRulePreviewSummariesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListRecommendedActionSummaries(ListRecommendedActionSummariesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides a summary of recommended actions based on specified filters. Management accounts and delegated administrators can retrieve recommended actions that include associated member accounts. You can associate a member account using AssociateAccounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListRecommendedActionSummaries(new ListRecommendedActionSummariesOperationRequest
    {
        XAmzTarget = XAmzTargetListRecommendedActionSummaries.ComputeOptimizerAutomationServiceListRecommendedActionSummaries,
    });
}
catch (ApiException<ListRecommendedActionSummariesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRecommendedActionSummariesOperationRequest](src/AmazonComputeOptimizer/Requests/Operations/ListRecommendedActionSummariesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[ListRecommendedActionSummariesError](src/AmazonComputeOptimizer/Errors/ListRecommendedActionSummariesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListRecommendedActions(ListRecommendedActionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the recommended actions based that match specified filters. Management accounts and delegated administrators can retrieve recommended actions that include associated member accounts. You can associate a member account using AssociateAccounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListRecommendedActions(new ListRecommendedActionsOperationRequest
    {
        XAmzTarget = XAmzTargetListRecommendedActions.ComputeOptimizerAutomationServiceListRecommendedActions,
    });
}
catch (ApiException<ListRecommendedActionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRecommendedActionsOperationRequest](src/AmazonComputeOptimizer/Requests/Operations/ListRecommendedActionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[ListRecommendedActionsError](src/AmazonComputeOptimizer/Errors/ListRecommendedActionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags for a specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.ComputeOptimizerAutomationServiceListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonComputeOptimizer/Requests/Operations/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonComputeOptimizer/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RollbackAutomationEvent(RollbackAutomationEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Initiates a rollback for a completed automation event. Management accounts and delegated administrators can only initiate a rollback for events belonging to associated member accounts. You can associate a member account using AssociateAccounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RollbackAutomationEvent(new RollbackAutomationEventOperationRequest
    {
        XAmzTarget = XAmzTargetAwsComputeOptimizerOperationsApi.ComputeOptimizerAutomationServiceRollbackAutomationEvent,
    });
}
catch (ApiException<RollbackAutomationEventError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RollbackAutomationEventOperationRequest](src/AmazonComputeOptimizer/Requests/Operations/RollbackAutomationEventOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[RollbackAutomationEventError](src/AmazonComputeOptimizer/Errors/RollbackAutomationEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds tags to the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.ComputeOptimizerAutomationServiceTagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonComputeOptimizer/Requests/Operations/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonComputeOptimizer/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.ComputeOptimizerAutomationServiceUntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonComputeOptimizer/Requests/Operations/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonComputeOptimizer/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateEnrollmentConfiguration(UpdateEnrollmentConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates your account’s Compute Optimizer Automation enrollment configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateEnrollmentConfiguration(new UpdateEnrollmentConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateEnrollmentConfiguration.ComputeOptimizerAutomationServiceUpdateEnrollmentConfiguration,
    });
}
catch (ApiException<UpdateEnrollmentConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEnrollmentConfigurationOperationRequest](src/AmazonComputeOptimizer/Requests/Operations/UpdateEnrollmentConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonComputeOptimizer/Core/Exceptions/ApiException.cs)&lt;[UpdateEnrollmentConfigurationError](src/AmazonComputeOptimizer/Errors/UpdateEnrollmentConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

