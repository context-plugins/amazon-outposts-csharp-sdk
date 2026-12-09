<!-- Generated file — do not edit; regenerated with the SDK. -->

# Sites — operations

Accessor: `client.Sites` · Source: `src/AmazonOutposts/Api/Sites.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSite

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSite(CreateSiteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateSiteOutput`
- **Error**: `ApiException<CreateSiteError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSiteRequest` | `src/AmazonOutposts/Requests/Sites/CreateSiteRequest.cs` |
| `SitesRequest` | `src/AmazonOutposts/Models/SitesRequest.cs` |
| `CreateSiteOutput` | `src/AmazonOutposts/Models/CreateSiteOutput.cs` |
| `CreateSiteError` | `src/AmazonOutposts/Errors/CreateSiteError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonOutposts/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonOutposts/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### DeleteSite

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSite(DeleteSiteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SiteId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteSiteError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSiteRequest` | `src/AmazonOutposts/Requests/Sites/DeleteSiteRequest.cs` |
| `DeleteSiteError` | `src/AmazonOutposts/Errors/DeleteSiteError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonOutposts/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### GetSite

- **Auth**: `options.Sigv4`
- **Signature**: `GetSite(GetSiteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SiteId`
- **Returns**: `GetSiteOutput`
- **Error**: `ApiException<GetSiteError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSiteRequest` | `src/AmazonOutposts/Requests/Sites/GetSiteRequest.cs` |
| `GetSiteOutput` | `src/AmazonOutposts/Models/GetSiteOutput.cs` |
| `GetSiteError` | `src/AmazonOutposts/Errors/GetSiteError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### GetSiteAddress2

- **Auth**: `options.Sigv4`
- **Signature**: `GetSiteAddress2(GetSiteAddress2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SiteId`, `AddressType`
- **Query params (wire ← C#)**: `AddressType` ← `AddressType`
- **Returns**: `GetSiteAddressOutput`
- **Error**: `ApiException<GetSiteAddress2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSiteAddress2Request` | `src/AmazonOutposts/Requests/Sites/GetSiteAddress2Request.cs` |
| `AddressTypeGetSiteAddress` | `src/AmazonOutposts/Models/Enums/AddressTypeGetSiteAddress.cs` |
| `GetSiteAddressOutput` | `src/AmazonOutposts/Models/GetSiteAddressOutput.cs` |
| `GetSiteAddress2Error` | `src/AmazonOutposts/Errors/GetSiteAddress2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### ListSites

- **Auth**: `options.Sigv4`
- **Signature**: `ListSites(ListSitesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `NextToken` ← `NextToken`, `MaxResults` ← `MaxResults`, `OperatingAddressCountryCodeFilter` ← `OperatingAddressCountryCodeFilter`, `OperatingAddressStateOrRegionFilter` ← `OperatingAddressStateOrRegionFilter`, `OperatingAddressCityFilter` ← `OperatingAddressCityFilter`
- **Returns**: `ListSitesOutput`
- **Error**: `ApiException<ListSitesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSitesRequest` | `src/AmazonOutposts/Requests/Sites/ListSitesRequest.cs` |
| `ListSitesOutput` | `src/AmazonOutposts/Models/ListSitesOutput.cs` |
| `ListSitesError` | `src/AmazonOutposts/Errors/ListSitesError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### UpdateSite

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSite(UpdateSiteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SiteId`
- **Returns**: `UpdateSiteOutput`
- **Error**: `ApiException<UpdateSiteError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSiteRequest` | `src/AmazonOutposts/Requests/Sites/UpdateSiteRequest.cs` |
| `SitesRequestUpdateSite` | `src/AmazonOutposts/Models/SitesRequestUpdateSite.cs` |
| `UpdateSiteOutput` | `src/AmazonOutposts/Models/UpdateSiteOutput.cs` |
| `UpdateSiteError` | `src/AmazonOutposts/Errors/UpdateSiteError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonOutposts/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### UpdateSiteAddress

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSiteAddress(UpdateSiteAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SiteId`
- **Returns**: `UpdateSiteAddressOutput`
- **Error**: `ApiException<UpdateSiteAddressError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSiteAddressRequest` | `src/AmazonOutposts/Requests/Sites/UpdateSiteAddressRequest.cs` |
| `SitesAddressRequest` | `src/AmazonOutposts/Models/SitesAddressRequest.cs` |
| `UpdateSiteAddressOutput` | `src/AmazonOutposts/Models/UpdateSiteAddressOutput.cs` |
| `UpdateSiteAddressError` | `src/AmazonOutposts/Errors/UpdateSiteAddressError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonOutposts/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### UpdateSiteRackPhysicalProperties

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSiteRackPhysicalProperties(UpdateSiteRackPhysicalPropertiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SiteId`
- **Returns**: `UpdateSiteRackPhysicalPropertiesOutput`
- **Error**: `ApiException<UpdateSiteRackPhysicalPropertiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSiteRackPhysicalPropertiesRequest` | `src/AmazonOutposts/Requests/Sites/UpdateSiteRackPhysicalPropertiesRequest.cs` |
| `SitesRackPhysicalPropertiesRequest` | `src/AmazonOutposts/Models/SitesRackPhysicalPropertiesRequest.cs` |
| `UpdateSiteRackPhysicalPropertiesOutput` | `src/AmazonOutposts/Models/UpdateSiteRackPhysicalPropertiesOutput.cs` |
| `UpdateSiteRackPhysicalPropertiesError` | `src/AmazonOutposts/Errors/UpdateSiteRackPhysicalPropertiesError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonOutposts/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

