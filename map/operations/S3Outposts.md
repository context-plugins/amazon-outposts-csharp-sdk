<!-- Generated file — do not edit; regenerated with the SDK. -->

# S3Outposts — operations

Accessor: `client.S3Outposts` · Source: `src/AmazonOutposts/Api/S3Outposts.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEndpoint

- **Server group**: `DefaultAwsOutpostsS3OutpostsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateEndpoint(CreateEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateEndpointResult`
- **Error**: `ApiException<CreateEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetOutpostOfflineException([NotNullWhen(true)] out OutpostOfflineException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetS3OutpostsConflictException([NotNullWhen(true)] out S3OutpostsConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEndpointRequest` | `src/AmazonOutposts/Requests/S3Outposts/CreateEndpointRequest.cs` |
| `S3OutpostsCreateEndpointRequest` | `src/AmazonOutposts/Models/S3OutpostsCreateEndpointRequest.cs` |
| `CreateEndpointResult` | `src/AmazonOutposts/Models/CreateEndpointResult.cs` |
| `CreateEndpointError` | `src/AmazonOutposts/Errors/CreateEndpointError.cs` |
| `OutpostOfflineException` | `src/AmazonOutposts/Models/OutpostOfflineException.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOutposts/Models/ResourceNotFoundException.cs` |
| `S3OutpostsConflictException` | `src/AmazonOutposts/Models/S3OutpostsConflictException.cs` |
| `ThrottlingException` | `src/AmazonOutposts/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### DeleteEndpoint

- **Server group**: `DefaultAwsOutpostsS3OutpostsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEndpoint(DeleteEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EndpointId`, `OutpostId`
- **Query params (wire ← C#)**: `endpointId` ← `EndpointId`, `outpostId` ← `OutpostId`
- **Returns**: `string`
- **Error**: `ApiException<DeleteEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetOutpostOfflineException([NotNullWhen(true)] out OutpostOfflineException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEndpointRequest` | `src/AmazonOutposts/Requests/S3Outposts/DeleteEndpointRequest.cs` |
| `DeleteEndpointError` | `src/AmazonOutposts/Errors/DeleteEndpointError.cs` |
| `OutpostOfflineException` | `src/AmazonOutposts/Models/OutpostOfflineException.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOutposts/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonOutposts/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### ListEndpoints

- **Server group**: `DefaultAwsOutpostsS3OutpostsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListEndpoints(ListEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListEndpointsResult`
- **Error**: `ApiException<ListEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEndpointsRequest` | `src/AmazonOutposts/Requests/S3Outposts/ListEndpointsRequest.cs` |
| `ListEndpointsResult` | `src/AmazonOutposts/Models/ListEndpointsResult.cs` |
| `ListEndpointsError` | `src/AmazonOutposts/Errors/ListEndpointsError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOutposts/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonOutposts/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### ListOutpostsWithS3

- **Server group**: `DefaultAwsOutpostsS3OutpostsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListOutpostsWithS3(ListOutpostsWithS3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListOutpostsWithS3Result`
- **Error**: `ApiException<ListOutpostsWithS3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOutpostsWithS3Request` | `src/AmazonOutposts/Requests/S3Outposts/ListOutpostsWithS3Request.cs` |
| `ListOutpostsWithS3Result` | `src/AmazonOutposts/Models/ListOutpostsWithS3Result.cs` |
| `ListOutpostsWithS3Error` | `src/AmazonOutposts/Errors/ListOutpostsWithS3Error.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonOutposts/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### ListSharedEndpoints

- **Server group**: `DefaultAwsOutpostsS3OutpostsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListSharedEndpoints(ListSharedEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OutpostId`
- **Query params (wire ← C#)**: `outpostId` ← `OutpostId`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListSharedEndpointsResult`
- **Error**: `ApiException<ListSharedEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSharedEndpointsRequest` | `src/AmazonOutposts/Requests/S3Outposts/ListSharedEndpointsRequest.cs` |
| `ListSharedEndpointsResult` | `src/AmazonOutposts/Models/ListSharedEndpointsResult.cs` |
| `ListSharedEndpointsError` | `src/AmazonOutposts/Errors/ListSharedEndpointsError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOutposts/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonOutposts/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

