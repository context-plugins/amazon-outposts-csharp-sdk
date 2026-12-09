<!-- Generated file — do not edit; regenerated with the SDK. -->

# Outposts — operations

Accessor: `client.Outposts` · Source: `src/AmazonOutposts/Api/Outposts.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateOutpost

- **Auth**: `options.Sigv4`
- **Signature**: `CreateOutpost(CreateOutpostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateOutpostOutput`
- **Error**: `ApiException<CreateOutpostError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOutpostRequest` | `src/AmazonOutposts/Requests/Outposts/CreateOutpostRequest.cs` |
| `OutpostsRequest` | `src/AmazonOutposts/Models/OutpostsRequest.cs` |
| `CreateOutpostOutput` | `src/AmazonOutposts/Models/CreateOutpostOutput.cs` |
| `CreateOutpostError` | `src/AmazonOutposts/Errors/CreateOutpostError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonOutposts/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonOutposts/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### DeleteOutpost

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteOutpost(DeleteOutpostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OutpostId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteOutpostError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteOutpostRequest` | `src/AmazonOutposts/Requests/Outposts/DeleteOutpostRequest.cs` |
| `DeleteOutpostError` | `src/AmazonOutposts/Errors/DeleteOutpostError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonOutposts/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### GetOutpost

- **Auth**: `options.Sigv4`
- **Signature**: `GetOutpost(GetOutpostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OutpostId`
- **Returns**: `GetOutpostOutput`
- **Error**: `ApiException<GetOutpostError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOutpostRequest` | `src/AmazonOutposts/Requests/Outposts/GetOutpostRequest.cs` |
| `GetOutpostOutput` | `src/AmazonOutposts/Models/GetOutpostOutput.cs` |
| `GetOutpostError` | `src/AmazonOutposts/Errors/GetOutpostError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### GetOutpostInstanceTypes

- **Auth**: `options.Sigv4`
- **Signature**: `GetOutpostInstanceTypes(GetOutpostInstanceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OutpostId`
- **Query params (wire ← C#)**: `NextToken` ← `NextToken`, `MaxResults` ← `MaxResults`
- **Returns**: `GetOutpostInstanceTypesOutput`
- **Error**: `ApiException<GetOutpostInstanceTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOutpostInstanceTypesRequest` | `src/AmazonOutposts/Requests/Outposts/GetOutpostInstanceTypesRequest.cs` |
| `GetOutpostInstanceTypesOutput` | `src/AmazonOutposts/Models/GetOutpostInstanceTypesOutput.cs` |
| `GetOutpostInstanceTypesError` | `src/AmazonOutposts/Errors/GetOutpostInstanceTypesError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### ListAssets2

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssets2(ListAssets2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OutpostIdentifier`
- **Query params (wire ← C#)**: `HostIdFilter` ← `HostIdFilter`, `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`, `StatusFilter` ← `StatusFilter`, `AssetTypeFilter` ← `AssetTypeFilter`
- **Returns**: `ListAssetsOutput`
- **Error**: `ApiException<ListAssets2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssets2Request` | `src/AmazonOutposts/Requests/Outposts/ListAssets2Request.cs` |
| `StatusFilter` | `src/AmazonOutposts/Models/Enums/StatusFilter.cs` |
| `AssetTypeFilter` | `src/AmazonOutposts/Models/Enums/AssetTypeFilter.cs` |
| `ListAssetsOutput` | `src/AmazonOutposts/Models/ListAssetsOutput.cs` |
| `ListAssets2Error` | `src/AmazonOutposts/Errors/ListAssets2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### ListOutposts

- **Auth**: `options.Sigv4`
- **Signature**: `ListOutposts(ListOutpostsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `NextToken` ← `NextToken`, `MaxResults` ← `MaxResults`, `LifeCycleStatusFilter` ← `LifeCycleStatusFilter`, `AvailabilityZoneFilter` ← `AvailabilityZoneFilter`, `AvailabilityZoneIdFilter` ← `AvailabilityZoneIdFilter`
- **Returns**: `ListOutpostsOutput`
- **Error**: `ApiException<ListOutpostsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOutpostsRequest` | `src/AmazonOutposts/Requests/Outposts/ListOutpostsRequest.cs` |
| `ListOutpostsOutput` | `src/AmazonOutposts/Models/ListOutpostsOutput.cs` |
| `ListOutpostsError` | `src/AmazonOutposts/Errors/ListOutpostsError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### UpdateOutpost

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateOutpost(UpdateOutpostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OutpostId`
- **Returns**: `UpdateOutpostOutput`
- **Error**: `ApiException<UpdateOutpostError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateOutpostRequest` | `src/AmazonOutposts/Requests/Outposts/UpdateOutpostRequest.cs` |
| `OutpostsRequestUpdateOutpost` | `src/AmazonOutposts/Models/OutpostsRequestUpdateOutpost.cs` |
| `UpdateOutpostOutput` | `src/AmazonOutposts/Models/UpdateOutpostOutput.cs` |
| `UpdateOutpostError` | `src/AmazonOutposts/Errors/UpdateOutpostError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonOutposts/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

