<!-- Generated file — do not edit; regenerated with the SDK. -->

# Capacity — operations

Accessor: `client.Capacity` · Source: `src/AmazonOutposts/Api/Capacity.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelCapacityTask

- **Auth**: `options.Sigv4`
- **Signature**: `CancelCapacityTask(CancelCapacityTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CapacityTaskId`, `OutpostIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CancelCapacityTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelCapacityTaskRequest` | `src/AmazonOutposts/Requests/Capacity/CancelCapacityTaskRequest.cs` |
| `CancelCapacityTaskError` | `src/AmazonOutposts/Errors/CancelCapacityTaskError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonOutposts/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### GetCapacityTask

- **Auth**: `options.Sigv4`
- **Signature**: `GetCapacityTask(GetCapacityTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CapacityTaskId`, `OutpostIdentifier`
- **Returns**: `GetCapacityTaskOutput`
- **Error**: `ApiException<GetCapacityTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCapacityTaskRequest` | `src/AmazonOutposts/Requests/Capacity/GetCapacityTaskRequest.cs` |
| `GetCapacityTaskOutput` | `src/AmazonOutposts/Models/GetCapacityTaskOutput.cs` |
| `GetCapacityTaskError` | `src/AmazonOutposts/Errors/GetCapacityTaskError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### ListCapacityTasks

- **Auth**: `options.Sigv4`
- **Signature**: `ListCapacityTasks(ListCapacityTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `OutpostIdentifierFilter` ← `OutpostIdentifierFilter`, `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`, `CapacityTaskStatusFilter` ← `CapacityTaskStatusFilter`
- **Returns**: `ListCapacityTasksOutput`
- **Error**: `ApiException<ListCapacityTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCapacityTasksRequest` | `src/AmazonOutposts/Requests/Capacity/ListCapacityTasksRequest.cs` |
| `CapacityTaskStatusFilter` | `src/AmazonOutposts/Models/Enums/CapacityTaskStatusFilter.cs` |
| `ListCapacityTasksOutput` | `src/AmazonOutposts/Models/ListCapacityTasksOutput.cs` |
| `ListCapacityTasksError` | `src/AmazonOutposts/Errors/ListCapacityTasksError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### StartCapacityTask

- **Auth**: `options.Sigv4`
- **Signature**: `StartCapacityTask(StartCapacityTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OutpostIdentifier`
- **Returns**: `StartCapacityTaskOutput`
- **Error**: `ApiException<StartCapacityTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartCapacityTaskRequest` | `src/AmazonOutposts/Requests/Capacity/StartCapacityTaskRequest.cs` |
| `OutpostsCapacityRequest` | `src/AmazonOutposts/Models/OutpostsCapacityRequest.cs` |
| `StartCapacityTaskOutput` | `src/AmazonOutposts/Models/StartCapacityTaskOutput.cs` |
| `StartCapacityTaskError` | `src/AmazonOutposts/Errors/StartCapacityTaskError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonOutposts/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

