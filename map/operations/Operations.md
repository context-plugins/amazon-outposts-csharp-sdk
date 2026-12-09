<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonOutposts/Api/Operations.cs` · 12 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePrivateConnectivityConfig

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePrivateConnectivityConfig(CreatePrivateConnectivityConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OutpostId`
- **Returns**: `CreatePrivateConnectivityConfigOutput`
- **Error**: `ApiException<CreatePrivateConnectivityConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePrivateConnectivityConfigRequest` | `src/AmazonOutposts/Requests/Operations/CreatePrivateConnectivityConfigRequest.cs` |
| `OutpostsPrivateConnectivityRequest` | `src/AmazonOutposts/Models/OutpostsPrivateConnectivityRequest.cs` |
| `CreatePrivateConnectivityConfigOutput` | `src/AmazonOutposts/Models/CreatePrivateConnectivityConfigOutput.cs` |
| `CreatePrivateConnectivityConfigError` | `src/AmazonOutposts/Errors/CreatePrivateConnectivityConfigError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonOutposts/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### CreateRenewal

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRenewal(CreateRenewalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateRenewalOutput`
- **Error**: `ApiException<CreateRenewalError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRenewalRequest` | `src/AmazonOutposts/Requests/Operations/CreateRenewalRequest.cs` |
| `RenewalsRequest` | `src/AmazonOutposts/Models/RenewalsRequest.cs` |
| `CreateRenewalOutput` | `src/AmazonOutposts/Models/CreateRenewalOutput.cs` |
| `CreateRenewalError` | `src/AmazonOutposts/Errors/CreateRenewalError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### GetOutpostBillingInformation

- **Auth**: `options.Sigv4`
- **Signature**: `GetOutpostBillingInformation(GetOutpostBillingInformationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OutpostIdentifier`
- **Query params (wire ← C#)**: `NextToken` ← `NextToken`, `MaxResults` ← `MaxResults`
- **Returns**: `GetOutpostBillingInformationOutput`
- **Error**: `ApiException<GetOutpostBillingInformationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOutpostBillingInformationRequest` | `src/AmazonOutposts/Requests/Operations/GetOutpostBillingInformationRequest.cs` |
| `GetOutpostBillingInformationOutput` | `src/AmazonOutposts/Models/GetOutpostBillingInformationOutput.cs` |
| `GetOutpostBillingInformationError` | `src/AmazonOutposts/Errors/GetOutpostBillingInformationError.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### GetOutpostSupportedInstanceTypes

- **Auth**: `options.Sigv4`
- **Signature**: `GetOutpostSupportedInstanceTypes(GetOutpostSupportedInstanceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OutpostIdentifier`
- **Query params (wire ← C#)**: `OrderId` ← `OrderId`, `AssetId` ← `AssetId`, `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `GetOutpostSupportedInstanceTypesOutput`
- **Error**: `ApiException<GetOutpostSupportedInstanceTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOutpostSupportedInstanceTypesRequest` | `src/AmazonOutposts/Requests/Operations/GetOutpostSupportedInstanceTypesRequest.cs` |
| `GetOutpostSupportedInstanceTypesOutput` | `src/AmazonOutposts/Models/GetOutpostSupportedInstanceTypesOutput.cs` |
| `GetOutpostSupportedInstanceTypesError` | `src/AmazonOutposts/Errors/GetOutpostSupportedInstanceTypesError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### GetPrivateConnectivityConfig

- **Auth**: `options.Sigv4`
- **Signature**: `GetPrivateConnectivityConfig(GetPrivateConnectivityConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OutpostId`
- **Returns**: `GetPrivateConnectivityConfigOutput`
- **Error**: `ApiException<GetPrivateConnectivityConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPrivateConnectivityConfigRequest` | `src/AmazonOutposts/Requests/Operations/GetPrivateConnectivityConfigRequest.cs` |
| `GetPrivateConnectivityConfigOutput` | `src/AmazonOutposts/Models/GetPrivateConnectivityConfigOutput.cs` |
| `GetPrivateConnectivityConfigError` | `src/AmazonOutposts/Errors/GetPrivateConnectivityConfigError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### GetRenewalPricing

- **Auth**: `options.Sigv4`
- **Signature**: `GetRenewalPricing(GetRenewalPricingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OutpostIdentifier`
- **Returns**: `GetRenewalPricingOutput`
- **Error**: `ApiException<GetRenewalPricingError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRenewalPricingRequest` | `src/AmazonOutposts/Requests/Operations/GetRenewalPricingRequest.cs` |
| `GetRenewalPricingOutput` | `src/AmazonOutposts/Models/GetRenewalPricingOutput.cs` |
| `GetRenewalPricingError` | `src/AmazonOutposts/Errors/GetRenewalPricingError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### GetSiteAddress

- **Auth**: `options.Sigv4`
- **Signature**: `GetSiteAddress(GetSiteAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SiteId`, `AddressType`
- **Query params (wire ← C#)**: `AddressType` ← `AddressType`
- **Returns**: `GetSiteAddressOutput`
- **Error**: `ApiException<GetSiteAddressError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSiteAddressRequest` | `src/AmazonOutposts/Requests/Operations/GetSiteAddressRequest.cs` |
| `AddressTypeGetSiteAddress` | `src/AmazonOutposts/Models/Enums/AddressTypeGetSiteAddress.cs` |
| `GetSiteAddressOutput` | `src/AmazonOutposts/Models/GetSiteAddressOutput.cs` |
| `GetSiteAddressError` | `src/AmazonOutposts/Errors/GetSiteAddressError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### ListAssetInstances

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssetInstances(ListAssetInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OutpostIdentifier`
- **Query params (wire ← C#)**: `AssetIdFilter` ← `AssetIdFilter`, `InstanceTypeFilter` ← `InstanceTypeFilter`, `AccountIdFilter` ← `AccountIdFilter`, `AwsServiceFilter` ← `AwsServiceFilter`, `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListAssetInstancesOutput`
- **Error**: `ApiException<ListAssetInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssetInstancesRequest` | `src/AmazonOutposts/Requests/Operations/ListAssetInstancesRequest.cs` |
| `AwsServiceFilter` | `src/AmazonOutposts/Models/Enums/AwsServiceFilter.cs` |
| `ListAssetInstancesOutput` | `src/AmazonOutposts/Models/ListAssetInstancesOutput.cs` |
| `ListAssetInstancesError` | `src/AmazonOutposts/Errors/ListAssetInstancesError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### ListAssets

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssets(ListAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OutpostIdentifier`
- **Query params (wire ← C#)**: `HostIdFilter` ← `HostIdFilter`, `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`, `StatusFilter` ← `StatusFilter`, `AssetTypeFilter` ← `AssetTypeFilter`
- **Returns**: `ListAssetsOutput`
- **Error**: `ApiException<ListAssetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssetsRequest` | `src/AmazonOutposts/Requests/Operations/ListAssetsRequest.cs` |
| `StatusFilter` | `src/AmazonOutposts/Models/Enums/StatusFilter.cs` |
| `AssetTypeFilter` | `src/AmazonOutposts/Models/Enums/AssetTypeFilter.cs` |
| `ListAssetsOutput` | `src/AmazonOutposts/Models/ListAssetsOutput.cs` |
| `ListAssetsError` | `src/AmazonOutposts/Errors/ListAssetsError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### ListBlockingInstancesForCapacityTask

- **Auth**: `options.Sigv4`
- **Signature**: `ListBlockingInstancesForCapacityTask(ListBlockingInstancesForCapacityTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OutpostIdentifier`, `CapacityTaskId`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListBlockingInstancesForCapacityTaskOutput`
- **Error**: `ApiException<ListBlockingInstancesForCapacityTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBlockingInstancesForCapacityTaskRequest` | `src/AmazonOutposts/Requests/Operations/ListBlockingInstancesForCapacityTaskRequest.cs` |
| `ListBlockingInstancesForCapacityTaskOutput` | `src/AmazonOutposts/Models/ListBlockingInstancesForCapacityTaskOutput.cs` |
| `ListBlockingInstancesForCapacityTaskError` | `src/AmazonOutposts/Errors/ListBlockingInstancesForCapacityTaskError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### ListOrderableInstanceTypes

- **Auth**: `options.Sigv4`
- **Signature**: `ListOrderableInstanceTypes(ListOrderableInstanceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `OutpostGenerationFilter` ← `OutpostGenerationFilter`, `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListOrderableInstanceTypesOutput`
- **Error**: `ApiException<ListOrderableInstanceTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOrderableInstanceTypesRequest` | `src/AmazonOutposts/Requests/Operations/ListOrderableInstanceTypesRequest.cs` |
| `OutpostGenerationFilter` | `src/AmazonOutposts/Models/Enums/OutpostGenerationFilter.cs` |
| `ListOrderableInstanceTypesOutput` | `src/AmazonOutposts/Models/ListOrderableInstanceTypesOutput.cs` |
| `ListOrderableInstanceTypesError` | `src/AmazonOutposts/Errors/ListOrderableInstanceTypesError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### StartOutpostDecommission

- **Auth**: `options.Sigv4`
- **Signature**: `StartOutpostDecommission(StartOutpostDecommissionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OutpostIdentifier`
- **Returns**: `StartOutpostDecommissionOutput`
- **Error**: `ApiException<StartOutpostDecommissionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartOutpostDecommissionRequest` | `src/AmazonOutposts/Requests/Operations/StartOutpostDecommissionRequest.cs` |
| `OutpostsDecommissionRequest` | `src/AmazonOutposts/Models/OutpostsDecommissionRequest.cs` |
| `StartOutpostDecommissionOutput` | `src/AmazonOutposts/Models/StartOutpostDecommissionOutput.cs` |
| `StartOutpostDecommissionError` | `src/AmazonOutposts/Errors/StartOutpostDecommissionError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonOutposts/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

