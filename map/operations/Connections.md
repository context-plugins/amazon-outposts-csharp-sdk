<!-- Generated file — do not edit; regenerated with the SDK. -->

# Connections — operations

Accessor: `client.Connections` · Source: `src/AmazonOutposts/Api/Connections.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetConnection

- **Auth**: `options.Sigv4`
- **Signature**: `GetConnection(GetConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectionId`
- **Returns**: `GetConnectionResponse`
- **Error**: `ApiException<GetConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConnectionRequest` | `src/AmazonOutposts/Requests/Connections/GetConnectionRequest.cs` |
| `GetConnectionResponse` | `src/AmazonOutposts/Models/GetConnectionResponse.cs` |
| `GetConnectionError` | `src/AmazonOutposts/Errors/GetConnectionError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### StartConnection

- **Auth**: `options.Sigv4`
- **Signature**: `StartConnection(StartConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartConnectionResponse`
- **Error**: `ApiException<StartConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartConnectionRequest` | `src/AmazonOutposts/Requests/Connections/StartConnectionRequest.cs` |
| `ConnectionsRequest` | `src/AmazonOutposts/Models/ConnectionsRequest.cs` |
| `StartConnectionResponse` | `src/AmazonOutposts/Models/StartConnectionResponse.cs` |
| `StartConnectionError` | `src/AmazonOutposts/Errors/StartConnectionError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

