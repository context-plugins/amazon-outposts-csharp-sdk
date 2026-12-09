<!-- Generated file — do not edit; regenerated with the SDK. -->

# Catalog — operations

Accessor: `client.Catalog` · Source: `src/AmazonOutposts/Api/Catalog.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCatalogItem

- **Auth**: `options.Sigv4`
- **Signature**: `GetCatalogItem(GetCatalogItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CatalogItemId`
- **Returns**: `GetCatalogItemOutput`
- **Error**: `ApiException<GetCatalogItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCatalogItemRequest` | `src/AmazonOutposts/Requests/Catalog/GetCatalogItemRequest.cs` |
| `GetCatalogItemOutput` | `src/AmazonOutposts/Models/GetCatalogItemOutput.cs` |
| `GetCatalogItemError` | `src/AmazonOutposts/Errors/GetCatalogItemError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### ListCatalogItems

- **Auth**: `options.Sigv4`
- **Signature**: `ListCatalogItems(ListCatalogItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `NextToken` ← `NextToken`, `MaxResults` ← `MaxResults`, `ItemClassFilter` ← `ItemClassFilter`, `SupportedStorageFilter` ← `SupportedStorageFilter`, `EC2FamilyFilter` ← `Ec2FamilyFilter`
- **Returns**: `ListCatalogItemsOutput`
- **Error**: `ApiException<ListCatalogItemsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCatalogItemsRequest` | `src/AmazonOutposts/Requests/Catalog/ListCatalogItemsRequest.cs` |
| `ItemClassFilter` | `src/AmazonOutposts/Models/Enums/ItemClassFilter.cs` |
| `SupportedStorageFilter` | `src/AmazonOutposts/Models/Enums/SupportedStorageFilter.cs` |
| `ListCatalogItemsOutput` | `src/AmazonOutposts/Models/ListCatalogItemsOutput.cs` |
| `ListCatalogItemsError` | `src/AmazonOutposts/Errors/ListCatalogItemsError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

