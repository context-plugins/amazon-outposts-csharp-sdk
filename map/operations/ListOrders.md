<!-- Generated file — do not edit; regenerated with the SDK. -->

# ListOrders — operations

Accessor: `client.ListOrders` · Source: `src/AmazonOutposts/Api/ListOrders.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListOrdersInvoke

- **Auth**: `options.Sigv4`
- **Signature**: `ListOrdersInvoke(ListOrdersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `OutpostIdentifierFilter` ← `OutpostIdentifierFilter`, `NextToken` ← `NextToken`, `MaxResults` ← `MaxResults`
- **Returns**: `ListOrdersOutput`
- **Error**: `ApiException<ListOrdersError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOrdersRequest` | `src/AmazonOutposts/Requests/ListOrders/ListOrdersRequest.cs` |
| `ListOrdersOutput` | `src/AmazonOutposts/Models/ListOrdersOutput.cs` |
| `ListOrdersError` | `src/AmazonOutposts/Errors/ListOrdersError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

