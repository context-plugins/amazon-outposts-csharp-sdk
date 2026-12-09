# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonOutpostsClient](src/AmazonOutposts/AmazonOutpostsClient.cs)

## Capacity

> Source: [Capacity](src/AmazonOutposts/Api/Capacity.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CancelCapacityTask(CancelCapacityTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels the capacity task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Capacity.CancelCapacityTask(new CancelCapacityTaskRequest
    {
        CapacityTaskId = "some example string",
        OutpostIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CancelCapacityTaskError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelCapacityTaskRequest](src/AmazonOutposts/Requests/Capacity/CancelCapacityTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[CancelCapacityTaskError](src/AmazonOutposts/Errors/CancelCapacityTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCapacityTaskOutput&gt; GetCapacityTask(GetCapacityTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets details of the specified capacity task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Capacity.GetCapacityTask(new GetCapacityTaskRequest
    {
        CapacityTaskId = "some example string",
        OutpostIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetCapacityTaskOutput
}
catch (ApiException<GetCapacityTaskError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCapacityTaskRequest](src/AmazonOutposts/Requests/Capacity/GetCapacityTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCapacityTaskOutput](src/AmazonOutposts/Models/GetCapacityTaskOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[GetCapacityTaskError](src/AmazonOutposts/Errors/GetCapacityTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCapacityTasksOutput&gt; ListCapacityTasks(ListCapacityTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the capacity tasks for your Amazon Web Services account. Use filters to return specific results. If you specify multiple filters, the results include only the resources that match all of the specified filters. For a filter where you can specify multiple values, the results include items that match any of the values that you specify for the filter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Capacity.ListCapacityTasks(new ListCapacityTasksRequest());
    // TODO: Handle 'response' of type ListCapacityTasksOutput
}
catch (ApiException<ListCapacityTasksError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCapacityTasksRequest](src/AmazonOutposts/Requests/Capacity/ListCapacityTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCapacityTasksOutput](src/AmazonOutposts/Models/ListCapacityTasksOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[ListCapacityTasksError](src/AmazonOutposts/Errors/ListCapacityTasksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartCapacityTaskOutput&gt; StartCapacityTask(StartCapacityTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the specified capacity task. You can have one active capacity task for each order and each Outpost.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Capacity.StartCapacityTask(new StartCapacityTaskRequest
    {
        OutpostIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type StartCapacityTaskOutput
}
catch (ApiException<StartCapacityTaskError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartCapacityTaskRequest](src/AmazonOutposts/Requests/Capacity/StartCapacityTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartCapacityTaskOutput](src/AmazonOutposts/Models/StartCapacityTaskOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[StartCapacityTaskError](src/AmazonOutposts/Errors/StartCapacityTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Catalog

> Source: [Catalog](src/AmazonOutposts/Api/Catalog.cs)

<details>
<summary><code>Task&lt;GetCatalogItemOutput&gt; GetCatalogItem(GetCatalogItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified catalog item.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Catalog.GetCatalogItem(new GetCatalogItemRequest
    {
        CatalogItemId = "some example string",
    });
    // TODO: Handle 'response' of type GetCatalogItemOutput
}
catch (ApiException<GetCatalogItemError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCatalogItemRequest](src/AmazonOutposts/Requests/Catalog/GetCatalogItemRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCatalogItemOutput](src/AmazonOutposts/Models/GetCatalogItemOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[GetCatalogItemError](src/AmazonOutposts/Errors/GetCatalogItemError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCatalogItemsOutput&gt; ListCatalogItems(ListCatalogItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the items in the catalog. Use filters to return specific results. If you specify multiple filters, the results include only the resources that match all of the specified filters. For a filter where you can specify multiple values, the results include items that match any of the values that you specify for the filter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Catalog.ListCatalogItems(new ListCatalogItemsRequest());
    // TODO: Handle 'response' of type ListCatalogItemsOutput
}
catch (ApiException<ListCatalogItemsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCatalogItemsRequest](src/AmazonOutposts/Requests/Catalog/ListCatalogItemsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCatalogItemsOutput](src/AmazonOutposts/Models/ListCatalogItemsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[ListCatalogItemsError](src/AmazonOutposts/Errors/ListCatalogItemsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Connections

> Source: [Connections](src/AmazonOutposts/Api/Connections.cs)

<details>
<summary><code>Task&lt;GetConnectionResponse&gt; GetConnection(GetConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services uses this action to install Outpost servers. Gets information about the specified connection. Use CloudTrail to monitor this action or Amazon Web Services managed policy for Amazon Web Services Outposts to secure it. For more information, see Amazon Web Services managed policies for Amazon Web Services Outposts and Logging Amazon Web Services Outposts API calls with Amazon Web Services CloudTrail in the Amazon Web Services Outposts User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connections.GetConnection(new GetConnectionRequest
    {
        ConnectionId = "some example string",
    });
    // TODO: Handle 'response' of type GetConnectionResponse
}
catch (ApiException<GetConnectionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConnectionRequest](src/AmazonOutposts/Requests/Connections/GetConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConnectionResponse](src/AmazonOutposts/Models/GetConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[GetConnectionError](src/AmazonOutposts/Errors/GetConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartConnectionResponse&gt; StartConnection(StartConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Web Services uses this action to install Outpost servers. Starts the connection required for Outpost server installation. Use CloudTrail to monitor this action or Amazon Web Services managed policy for Amazon Web Services Outposts to secure it. For more information, see Amazon Web Services managed policies for Amazon Web Services Outposts and Logging Amazon Web Services Outposts API calls with Amazon Web Services CloudTrail in the Amazon Web Services Outposts User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connections.StartConnection(new StartConnectionRequest());
    // TODO: Handle 'response' of type StartConnectionResponse
}
catch (ApiException<StartConnectionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartConnectionRequest](src/AmazonOutposts/Requests/Connections/StartConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartConnectionResponse](src/AmazonOutposts/Models/StartConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[StartConnectionError](src/AmazonOutposts/Errors/StartConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ListOrders

> Source: [ListOrders](src/AmazonOutposts/Api/ListOrders.cs)

<details>
<summary><code>Task&lt;ListOrdersOutput&gt; ListOrdersInvoke(ListOrdersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Outpost orders for your Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListOrders.ListOrdersInvoke(new ListOrdersRequest());
    // TODO: Handle 'response' of type ListOrdersOutput
}
catch (ApiException<ListOrdersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOrdersRequest](src/AmazonOutposts/Requests/ListOrders/ListOrdersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListOrdersOutput](src/AmazonOutposts/Models/ListOrdersOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[ListOrdersError](src/AmazonOutposts/Errors/ListOrdersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonOutposts/Api/Operations.cs)

<details>
<summary><code>Task&lt;CreatePrivateConnectivityConfigOutput&gt; CreatePrivateConnectivityConfig(CreatePrivateConnectivityConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates the private connectivity configuration for the specified Outpost. Private connectivity establishes a service link VPN connection between the Outpost and its home Amazon Web Services Region using a VPC and subnet that you specify, which allows the service link traffic to flow through your VPC and minimizes public internet exposure.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreatePrivateConnectivityConfig(new CreatePrivateConnectivityConfigRequest
    {
        OutpostId = "some example string",
    });
    // TODO: Handle 'response' of type CreatePrivateConnectivityConfigOutput
}
catch (ApiException<CreatePrivateConnectivityConfigError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePrivateConnectivityConfigRequest](src/AmazonOutposts/Requests/Operations/CreatePrivateConnectivityConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePrivateConnectivityConfigOutput](src/AmazonOutposts/Models/CreatePrivateConnectivityConfigOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[CreatePrivateConnectivityConfigError](src/AmazonOutposts/Errors/CreatePrivateConnectivityConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateRenewalOutput&gt; CreateRenewal(CreateRenewalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a renewal contract for the specified Outpost.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateRenewal(new CreateRenewalRequest());
    // TODO: Handle 'response' of type CreateRenewalOutput
}
catch (ApiException<CreateRenewalError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRenewalRequest](src/AmazonOutposts/Requests/Operations/CreateRenewalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRenewalOutput](src/AmazonOutposts/Models/CreateRenewalOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[CreateRenewalError](src/AmazonOutposts/Errors/CreateRenewalError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetOutpostBillingInformationOutput&gt; GetOutpostBillingInformation(GetOutpostBillingInformationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets current and historical billing information about the specified Outpost.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetOutpostBillingInformation(new GetOutpostBillingInformationRequest
    {
        OutpostIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetOutpostBillingInformationOutput
}
catch (ApiException<GetOutpostBillingInformationError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOutpostBillingInformationRequest](src/AmazonOutposts/Requests/Operations/GetOutpostBillingInformationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetOutpostBillingInformationOutput](src/AmazonOutposts/Models/GetOutpostBillingInformationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[GetOutpostBillingInformationError](src/AmazonOutposts/Errors/GetOutpostBillingInformationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetOutpostSupportedInstanceTypesOutput&gt; GetOutpostSupportedInstanceTypes(GetOutpostSupportedInstanceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the instance types that an Outpost can support in InstanceTypeCapacity. This will generally include instance types that are not currently configured and therefore cannot be launched with the current Outpost capacity configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetOutpostSupportedInstanceTypes(new GetOutpostSupportedInstanceTypesRequest
    {
        OutpostIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetOutpostSupportedInstanceTypesOutput
}
catch (ApiException<GetOutpostSupportedInstanceTypesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOutpostSupportedInstanceTypesRequest](src/AmazonOutposts/Requests/Operations/GetOutpostSupportedInstanceTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetOutpostSupportedInstanceTypesOutput](src/AmazonOutposts/Models/GetOutpostSupportedInstanceTypesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[GetOutpostSupportedInstanceTypesError](src/AmazonOutposts/Errors/GetOutpostSupportedInstanceTypesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPrivateConnectivityConfigOutput&gt; GetPrivateConnectivityConfig(GetPrivateConnectivityConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the private connectivity configuration for the specified Outpost.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetPrivateConnectivityConfig(new GetPrivateConnectivityConfigRequest
    {
        OutpostId = "some example string",
    });
    // TODO: Handle 'response' of type GetPrivateConnectivityConfigOutput
}
catch (ApiException<GetPrivateConnectivityConfigError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPrivateConnectivityConfigRequest](src/AmazonOutposts/Requests/Operations/GetPrivateConnectivityConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPrivateConnectivityConfigOutput](src/AmazonOutposts/Models/GetPrivateConnectivityConfigOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[GetPrivateConnectivityConfigError](src/AmazonOutposts/Errors/GetPrivateConnectivityConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRenewalPricingOutput&gt; GetRenewalPricing(GetRenewalPricingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets all available renewal pricing options for the specified Outpost.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetRenewalPricing(new GetRenewalPricingRequest
    {
        OutpostIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetRenewalPricingOutput
}
catch (ApiException<GetRenewalPricingError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRenewalPricingRequest](src/AmazonOutposts/Requests/Operations/GetRenewalPricingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRenewalPricingOutput](src/AmazonOutposts/Models/GetRenewalPricingOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[GetRenewalPricingError](src/AmazonOutposts/Errors/GetRenewalPricingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSiteAddressOutput&gt; GetSiteAddress(GetSiteAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the site address of the specified site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetSiteAddress(new GetSiteAddressRequest
    {
        SiteId = "some example string",
        AddressType = AddressTypeGetSiteAddress.ShippingAddress,
    });
    // TODO: Handle 'response' of type GetSiteAddressOutput
}
catch (ApiException<GetSiteAddressError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSiteAddressRequest](src/AmazonOutposts/Requests/Operations/GetSiteAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSiteAddressOutput](src/AmazonOutposts/Models/GetSiteAddressOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[GetSiteAddressError](src/AmazonOutposts/Errors/GetSiteAddressError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssetInstancesOutput&gt; ListAssetInstances(ListAssetInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A list of Amazon EC2 instances, belonging to all accounts, running on the specified Outpost. Does not include Amazon EBS or Amazon S3 instances.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListAssetInstances(new ListAssetInstancesRequest
    {
        OutpostIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListAssetInstancesOutput
}
catch (ApiException<ListAssetInstancesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssetInstancesRequest](src/AmazonOutposts/Requests/Operations/ListAssetInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssetInstancesOutput](src/AmazonOutposts/Models/ListAssetInstancesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[ListAssetInstancesError](src/AmazonOutposts/Errors/ListAssetInstancesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssetsOutput&gt; ListAssets(ListAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the hardware assets for the specified Outpost. Use filters to return specific results. If you specify multiple filters, the results include only the resources that match all of the specified filters. For a filter where you can specify multiple values, the results include items that match any of the values that you specify for the filter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListAssets(new ListAssetsRequest
    {
        OutpostIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListAssetsOutput
}
catch (ApiException<ListAssetsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssetsRequest](src/AmazonOutposts/Requests/Operations/ListAssetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssetsOutput](src/AmazonOutposts/Models/ListAssetsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[ListAssetsError](src/AmazonOutposts/Errors/ListAssetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBlockingInstancesForCapacityTaskOutput&gt; ListBlockingInstancesForCapacityTask(ListBlockingInstancesForCapacityTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A list of Amazon EC2 instances running on the Outpost and belonging to the account that initiated the capacity task. Use this list to specify the instances you cannot stop to free up capacity to run the capacity task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListBlockingInstancesForCapacityTask(
        new ListBlockingInstancesForCapacityTaskRequest
        {
            OutpostIdentifier = "some example string",
            CapacityTaskId = "some example string",
        });
    // TODO: Handle 'response' of type ListBlockingInstancesForCapacityTaskOutput
}
catch (ApiException<ListBlockingInstancesForCapacityTaskError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBlockingInstancesForCapacityTaskRequest](src/AmazonOutposts/Requests/Operations/ListBlockingInstancesForCapacityTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBlockingInstancesForCapacityTaskOutput](src/AmazonOutposts/Models/ListBlockingInstancesForCapacityTaskOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[ListBlockingInstancesForCapacityTaskError](src/AmazonOutposts/Errors/ListBlockingInstancesForCapacityTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListOrderableInstanceTypesOutput&gt; ListOrderableInstanceTypes(ListOrderableInstanceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the instance types that can be ordered for an Outpost. You can filter the results by Outpost generation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListOrderableInstanceTypes(new ListOrderableInstanceTypesRequest());
    // TODO: Handle 'response' of type ListOrderableInstanceTypesOutput
}
catch (ApiException<ListOrderableInstanceTypesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOrderableInstanceTypesRequest](src/AmazonOutposts/Requests/Operations/ListOrderableInstanceTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListOrderableInstanceTypesOutput](src/AmazonOutposts/Models/ListOrderableInstanceTypesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[ListOrderableInstanceTypesError](src/AmazonOutposts/Errors/ListOrderableInstanceTypesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartOutpostDecommissionOutput&gt; StartOutpostDecommission(StartOutpostDecommissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the decommission process to return the Outposts racks or servers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartOutpostDecommission(new StartOutpostDecommissionRequest
    {
        OutpostIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type StartOutpostDecommissionOutput
}
catch (ApiException<StartOutpostDecommissionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartOutpostDecommissionRequest](src/AmazonOutposts/Requests/Operations/StartOutpostDecommissionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartOutpostDecommissionOutput](src/AmazonOutposts/Models/StartOutpostDecommissionOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[StartOutpostDecommissionError](src/AmazonOutposts/Errors/StartOutpostDecommissionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Orders

> Source: [Orders](src/AmazonOutposts/Api/Orders.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CancelOrder(CancelOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels the specified order for an Outpost.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Orders.CancelOrder(new CancelOrderRequest { OrderId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CancelOrderError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelOrderRequest](src/AmazonOutposts/Requests/Orders/CancelOrderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[CancelOrderError](src/AmazonOutposts/Errors/CancelOrderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateOrderOutput&gt; CreateOrder(CreateOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an order for an Outpost.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Orders.CreateOrder(new CreateOrderRequest());
    // TODO: Handle 'response' of type CreateOrderOutput
}
catch (ApiException<CreateOrderError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateOrderRequest](src/AmazonOutposts/Requests/Orders/CreateOrderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateOrderOutput](src/AmazonOutposts/Models/CreateOrderOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[CreateOrderError](src/AmazonOutposts/Errors/CreateOrderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetOrderOutput&gt; GetOrder(GetOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified order.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Orders.GetOrder(new GetOrderRequest { OrderId = "some example string" });
    // TODO: Handle 'response' of type GetOrderOutput
}
catch (ApiException<GetOrderError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOrderRequest](src/AmazonOutposts/Requests/Orders/GetOrderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetOrderOutput](src/AmazonOutposts/Models/GetOrderOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[GetOrderError](src/AmazonOutposts/Errors/GetOrderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Outposts

> Source: [Outposts](src/AmazonOutposts/Api/Outposts.cs)

<details>
<summary><code>Task&lt;CreateOutpostOutput&gt; CreateOutpost(CreateOutpostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Outpost. You can specify either an Availability one or an AZ ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Outposts.CreateOutpost(new CreateOutpostRequest());
    // TODO: Handle 'response' of type CreateOutpostOutput
}
catch (ApiException<CreateOutpostError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateOutpostRequest](src/AmazonOutposts/Requests/Outposts/CreateOutpostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateOutpostOutput](src/AmazonOutposts/Models/CreateOutpostOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[CreateOutpostError](src/AmazonOutposts/Errors/CreateOutpostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteOutpost(DeleteOutpostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified Outpost.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Outposts.DeleteOutpost(new DeleteOutpostRequest { OutpostId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteOutpostError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteOutpostRequest](src/AmazonOutposts/Requests/Outposts/DeleteOutpostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[DeleteOutpostError](src/AmazonOutposts/Errors/DeleteOutpostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetOutpostOutput&gt; GetOutpost(GetOutpostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified Outpost.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Outposts.GetOutpost(new GetOutpostRequest { OutpostId = "some example string" });
    // TODO: Handle 'response' of type GetOutpostOutput
}
catch (ApiException<GetOutpostError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOutpostRequest](src/AmazonOutposts/Requests/Outposts/GetOutpostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetOutpostOutput](src/AmazonOutposts/Models/GetOutpostOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[GetOutpostError](src/AmazonOutposts/Errors/GetOutpostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetOutpostInstanceTypesOutput&gt; GetOutpostInstanceTypes(GetOutpostInstanceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the instance types for the specified Outpost.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Outposts.GetOutpostInstanceTypes(new GetOutpostInstanceTypesRequest
    {
        OutpostId = "some example string",
    });
    // TODO: Handle 'response' of type GetOutpostInstanceTypesOutput
}
catch (ApiException<GetOutpostInstanceTypesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOutpostInstanceTypesRequest](src/AmazonOutposts/Requests/Outposts/GetOutpostInstanceTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetOutpostInstanceTypesOutput](src/AmazonOutposts/Models/GetOutpostInstanceTypesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[GetOutpostInstanceTypesError](src/AmazonOutposts/Errors/GetOutpostInstanceTypesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssetsOutput&gt; ListAssets2(ListAssets2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the hardware assets for the specified Outpost. Use filters to return specific results. If you specify multiple filters, the results include only the resources that match all of the specified filters. For a filter where you can specify multiple values, the results include items that match any of the values that you specify for the filter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Outposts.ListAssets2(new ListAssets2Request
    {
        OutpostIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListAssetsOutput
}
catch (ApiException<ListAssets2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssets2Request](src/AmazonOutposts/Requests/Outposts/ListAssets2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssetsOutput](src/AmazonOutposts/Models/ListAssetsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[ListAssets2Error](src/AmazonOutposts/Errors/ListAssets2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListOutpostsOutput&gt; ListOutposts(ListOutpostsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Outposts for your Amazon Web Services account. Use filters to return specific results. If you specify multiple filters, the results include only the resources that match all of the specified filters. For a filter where you can specify multiple values, the results include items that match any of the values that you specify for the filter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Outposts.ListOutposts(new ListOutpostsRequest());
    // TODO: Handle 'response' of type ListOutpostsOutput
}
catch (ApiException<ListOutpostsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOutpostsRequest](src/AmazonOutposts/Requests/Outposts/ListOutpostsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListOutpostsOutput](src/AmazonOutposts/Models/ListOutpostsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[ListOutpostsError](src/AmazonOutposts/Errors/ListOutpostsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateOutpostOutput&gt; UpdateOutpost(UpdateOutpostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an Outpost.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Outposts.UpdateOutpost(new UpdateOutpostRequest { OutpostId = "some example string" });
    // TODO: Handle 'response' of type UpdateOutpostOutput
}
catch (ApiException<UpdateOutpostError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateOutpostRequest](src/AmazonOutposts/Requests/Outposts/UpdateOutpostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateOutpostOutput](src/AmazonOutposts/Models/UpdateOutpostOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[UpdateOutpostError](src/AmazonOutposts/Errors/UpdateOutpostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Quotes

> Source: [Quotes](src/AmazonOutposts/Api/Quotes.cs)

<details>
<summary><code>Task&lt;CreateQuoteOutput&gt; CreateQuote(CreateQuoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a quote for an Outpost. A quote provides pricing and configuration options based on the requested capacity. You can optionally associate the quote with an existing Outpost or create a standalone quote by specifying only the country code and requested capacities.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Quotes.CreateQuote(new CreateQuoteRequest());
    // TODO: Handle 'response' of type CreateQuoteOutput
}
catch (ApiException<CreateQuoteError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateQuoteRequest](src/AmazonOutposts/Requests/Quotes/CreateQuoteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateQuoteOutput](src/AmazonOutposts/Models/CreateQuoteOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[CreateQuoteError](src/AmazonOutposts/Errors/CreateQuoteError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteQuote(DeleteQuoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified quote.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Quotes.DeleteQuote(new DeleteQuoteRequest { QuoteIdentifier = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteQuoteError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteQuoteRequest](src/AmazonOutposts/Requests/Quotes/DeleteQuoteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[DeleteQuoteError](src/AmazonOutposts/Errors/DeleteQuoteError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetQuoteOutput&gt; GetQuote(GetQuoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified quote.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Quotes.GetQuote(new GetQuoteRequest { QuoteIdentifier = "some example string" });
    // TODO: Handle 'response' of type GetQuoteOutput
}
catch (ApiException<GetQuoteError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetQuoteRequest](src/AmazonOutposts/Requests/Quotes/GetQuoteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetQuoteOutput](src/AmazonOutposts/Models/GetQuoteOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[GetQuoteError](src/AmazonOutposts/Errors/GetQuoteError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListQuotesOutput&gt; ListQuotes(ListQuotesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the quotes for your Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Quotes.ListQuotes(new ListQuotesRequest());
    // TODO: Handle 'response' of type ListQuotesOutput
}
catch (ApiException<ListQuotesError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListQuotesRequest](src/AmazonOutposts/Requests/Quotes/ListQuotesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListQuotesOutput](src/AmazonOutposts/Models/ListQuotesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[ListQuotesError](src/AmazonOutposts/Errors/ListQuotesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateQuoteOutput&gt; UpdateQuote(UpdateQuoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified quote. You can modify the requested capacities, constraints, payment options, payment terms, or Outpost association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Quotes.UpdateQuote(new UpdateQuoteRequest { QuoteIdentifier = "some example string" });
    // TODO: Handle 'response' of type UpdateQuoteOutput
}
catch (ApiException<UpdateQuoteError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateQuoteRequest](src/AmazonOutposts/Requests/Quotes/UpdateQuoteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateQuoteOutput](src/AmazonOutposts/Models/UpdateQuoteOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[UpdateQuoteError](src/AmazonOutposts/Errors/UpdateQuoteError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## S3Outposts

> Source: [S3Outposts](src/AmazonOutposts/Api/S3Outposts.cs)

<details>
<summary><code>Task&lt;CreateEndpointResult&gt; CreateEndpoint(CreateEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an endpoint and associates it with the specified Outpost. It can take up to 5 minutes for this action to finish. Related actions include: DeleteEndpoint ListEndpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.S3Outposts.CreateEndpoint(new CreateEndpointRequest());
    // TODO: Handle 'response' of type CreateEndpointResult
}
catch (ApiException<CreateEndpointError> ex)
{
    if (ex.Error.TryGetOutpostOfflineException(out var error))
    {
        // TODO: Handle 'error' of type OutpostOfflineException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEndpointRequest](src/AmazonOutposts/Requests/S3Outposts/CreateEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateEndpointResult](src/AmazonOutposts/Models/CreateEndpointResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[CreateEndpointError](src/AmazonOutposts/Errors/CreateEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteEndpoint(DeleteEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an endpoint. It can take up to 5 minutes for this action to finish. Related actions include: CreateEndpoint ListEndpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.S3Outposts.DeleteEndpoint(new DeleteEndpointRequest
    {
        EndpointId = "some example string",
        OutpostId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteEndpointError> ex)
{
    if (ex.Error.TryGetOutpostOfflineException(out var error))
    {
        // TODO: Handle 'error' of type OutpostOfflineException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEndpointRequest](src/AmazonOutposts/Requests/S3Outposts/DeleteEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[DeleteEndpointError](src/AmazonOutposts/Errors/DeleteEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEndpointsResult&gt; ListEndpoints(ListEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists endpoints associated with the specified Outpost. Related actions include: CreateEndpoint DeleteEndpoint

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.S3Outposts.ListEndpoints(new ListEndpointsRequest());
    // TODO: Handle 'response' of type ListEndpointsResult
}
catch (ApiException<ListEndpointsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEndpointsRequest](src/AmazonOutposts/Requests/S3Outposts/ListEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEndpointsResult](src/AmazonOutposts/Models/ListEndpointsResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[ListEndpointsError](src/AmazonOutposts/Errors/ListEndpointsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListOutpostsWithS3Result&gt; ListOutpostsWithS3(ListOutpostsWithS3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Outposts with S3 on Outposts capacity for your Amazon Web Services account. Includes S3 on Outposts that you have access to as the Outposts owner, or as a shared user from Resource Access Manager (RAM).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.S3Outposts.ListOutpostsWithS3(new ListOutpostsWithS3Request());
    // TODO: Handle 'response' of type ListOutpostsWithS3Result
}
catch (ApiException<ListOutpostsWithS3Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOutpostsWithS3Request](src/AmazonOutposts/Requests/S3Outposts/ListOutpostsWithS3Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListOutpostsWithS3Result](src/AmazonOutposts/Models/ListOutpostsWithS3Result.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[ListOutpostsWithS3Error](src/AmazonOutposts/Errors/ListOutpostsWithS3Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSharedEndpointsResult&gt; ListSharedEndpoints(ListSharedEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all endpoints associated with an Outpost that has been shared by Amazon Web Services Resource Access Manager (RAM). Related actions include: CreateEndpoint DeleteEndpoint

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.S3Outposts.ListSharedEndpoints(new ListSharedEndpointsRequest
    {
        OutpostId = "some example string",
    });
    // TODO: Handle 'response' of type ListSharedEndpointsResult
}
catch (ApiException<ListSharedEndpointsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSharedEndpointsRequest](src/AmazonOutposts/Requests/S3Outposts/ListSharedEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSharedEndpointsResult](src/AmazonOutposts/Models/ListSharedEndpointsResult.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[ListSharedEndpointsError](src/AmazonOutposts/Errors/ListSharedEndpointsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Sites

> Source: [Sites](src/AmazonOutposts/Api/Sites.cs)

<details>
<summary><code>Task&lt;CreateSiteOutput&gt; CreateSite(CreateSiteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a site for an Outpost.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sites.CreateSite(new CreateSiteRequest());
    // TODO: Handle 'response' of type CreateSiteOutput
}
catch (ApiException<CreateSiteError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSiteRequest](src/AmazonOutposts/Requests/Sites/CreateSiteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSiteOutput](src/AmazonOutposts/Models/CreateSiteOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[CreateSiteError](src/AmazonOutposts/Errors/CreateSiteError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteSite(DeleteSiteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sites.DeleteSite(new DeleteSiteRequest { SiteId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteSiteError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSiteRequest](src/AmazonOutposts/Requests/Sites/DeleteSiteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[DeleteSiteError](src/AmazonOutposts/Errors/DeleteSiteError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSiteOutput&gt; GetSite(GetSiteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified Outpost site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sites.GetSite(new GetSiteRequest { SiteId = "some example string" });
    // TODO: Handle 'response' of type GetSiteOutput
}
catch (ApiException<GetSiteError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSiteRequest](src/AmazonOutposts/Requests/Sites/GetSiteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSiteOutput](src/AmazonOutposts/Models/GetSiteOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[GetSiteError](src/AmazonOutposts/Errors/GetSiteError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSiteAddressOutput&gt; GetSiteAddress2(GetSiteAddress2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the site address of the specified site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sites.GetSiteAddress2(new GetSiteAddress2Request
    {
        SiteId = "some example string",
        AddressType = AddressTypeGetSiteAddress.ShippingAddress,
    });
    // TODO: Handle 'response' of type GetSiteAddressOutput
}
catch (ApiException<GetSiteAddress2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSiteAddress2Request](src/AmazonOutposts/Requests/Sites/GetSiteAddress2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSiteAddressOutput](src/AmazonOutposts/Models/GetSiteAddressOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[GetSiteAddress2Error](src/AmazonOutposts/Errors/GetSiteAddress2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSitesOutput&gt; ListSites(ListSitesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Outpost sites for your Amazon Web Services account. Use filters to return specific results. Use filters to return specific results. If you specify multiple filters, the results include only the resources that match all of the specified filters. For a filter where you can specify multiple values, the results include items that match any of the values that you specify for the filter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sites.ListSites(new ListSitesRequest());
    // TODO: Handle 'response' of type ListSitesOutput
}
catch (ApiException<ListSitesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSitesRequest](src/AmazonOutposts/Requests/Sites/ListSitesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSitesOutput](src/AmazonOutposts/Models/ListSitesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[ListSitesError](src/AmazonOutposts/Errors/ListSitesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateSiteOutput&gt; UpdateSite(UpdateSiteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified site.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sites.UpdateSite(new UpdateSiteRequest { SiteId = "some example string" });
    // TODO: Handle 'response' of type UpdateSiteOutput
}
catch (ApiException<UpdateSiteError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSiteRequest](src/AmazonOutposts/Requests/Sites/UpdateSiteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateSiteOutput](src/AmazonOutposts/Models/UpdateSiteOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[UpdateSiteError](src/AmazonOutposts/Errors/UpdateSiteError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateSiteAddressOutput&gt; UpdateSiteAddress(UpdateSiteAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the address of the specified site. You can't update a site address if there is an order in progress. You must wait for the order to complete or cancel the order. You can update the operating address before you place an order at the site, or after all Outposts that belong to the site have been deactivated.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sites.UpdateSiteAddress(new UpdateSiteAddressRequest
    {
        SiteId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateSiteAddressOutput
}
catch (ApiException<UpdateSiteAddressError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSiteAddressRequest](src/AmazonOutposts/Requests/Sites/UpdateSiteAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateSiteAddressOutput](src/AmazonOutposts/Models/UpdateSiteAddressOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[UpdateSiteAddressError](src/AmazonOutposts/Errors/UpdateSiteAddressError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateSiteRackPhysicalPropertiesOutput&gt; UpdateSiteRackPhysicalProperties(UpdateSiteRackPhysicalPropertiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update the physical and logistical details for a rack at a site. For more information about hardware requirements for racks, see Network readiness checklist in the Amazon Web Services Outposts User Guide. To update a rack at a site with an order of IN_PROGRESS, you must wait for the order to complete or cancel the order.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sites.UpdateSiteRackPhysicalProperties(new UpdateSiteRackPhysicalPropertiesRequest
    {
        SiteId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateSiteRackPhysicalPropertiesOutput
}
catch (ApiException<UpdateSiteRackPhysicalPropertiesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSiteRackPhysicalPropertiesRequest](src/AmazonOutposts/Requests/Sites/UpdateSiteRackPhysicalPropertiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateSiteRackPhysicalPropertiesOutput](src/AmazonOutposts/Models/UpdateSiteRackPhysicalPropertiesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[UpdateSiteRackPhysicalPropertiesError](src/AmazonOutposts/Errors/UpdateSiteRackPhysicalPropertiesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonOutposts/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags for the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonOutposts/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonOutposts/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonOutposts/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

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
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonOutposts/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonOutposts/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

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
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonOutposts/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonOutposts/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonOutposts/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

