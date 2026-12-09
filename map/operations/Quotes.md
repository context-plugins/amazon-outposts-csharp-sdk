<!-- Generated file — do not edit; regenerated with the SDK. -->

# Quotes — operations

Accessor: `client.Quotes` · Source: `src/AmazonOutposts/Api/Quotes.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateQuote

- **Auth**: `options.Sigv4`
- **Signature**: `CreateQuote(CreateQuoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateQuoteOutput`
- **Error**: `ApiException<CreateQuoteError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateQuoteRequest` | `src/AmazonOutposts/Requests/Quotes/CreateQuoteRequest.cs` |
| `QuotesRequest` | `src/AmazonOutposts/Models/QuotesRequest.cs` |
| `CreateQuoteOutput` | `src/AmazonOutposts/Models/CreateQuoteOutput.cs` |
| `CreateQuoteError` | `src/AmazonOutposts/Errors/CreateQuoteError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### DeleteQuote

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteQuote(DeleteQuoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `QuoteIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteQuoteError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteQuoteRequest` | `src/AmazonOutposts/Requests/Quotes/DeleteQuoteRequest.cs` |
| `DeleteQuoteError` | `src/AmazonOutposts/Errors/DeleteQuoteError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### GetQuote

- **Auth**: `options.Sigv4`
- **Signature**: `GetQuote(GetQuoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `QuoteIdentifier`
- **Returns**: `GetQuoteOutput`
- **Error**: `ApiException<GetQuoteError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetQuoteRequest` | `src/AmazonOutposts/Requests/Quotes/GetQuoteRequest.cs` |
| `GetQuoteOutput` | `src/AmazonOutposts/Models/GetQuoteOutput.cs` |
| `GetQuoteError` | `src/AmazonOutposts/Errors/GetQuoteError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### ListQuotes

- **Auth**: `options.Sigv4`
- **Signature**: `ListQuotes(ListQuotesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `NextToken` ← `NextToken`, `MaxResults` ← `MaxResults`
- **Returns**: `ListQuotesOutput`
- **Error**: `ApiException<ListQuotesError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListQuotesRequest` | `src/AmazonOutposts/Requests/Quotes/ListQuotesRequest.cs` |
| `ListQuotesOutput` | `src/AmazonOutposts/Models/ListQuotesOutput.cs` |
| `ListQuotesError` | `src/AmazonOutposts/Errors/ListQuotesError.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

### UpdateQuote

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateQuote(UpdateQuoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `QuoteIdentifier`
- **Returns**: `UpdateQuoteOutput`
- **Error**: `ApiException<UpdateQuoteError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateQuoteRequest` | `src/AmazonOutposts/Requests/Quotes/UpdateQuoteRequest.cs` |
| `QuotesRequestUpdateQuote` | `src/AmazonOutposts/Models/QuotesRequestUpdateQuote.cs` |
| `UpdateQuoteOutput` | `src/AmazonOutposts/Models/UpdateQuoteOutput.cs` |
| `UpdateQuoteError` | `src/AmazonOutposts/Errors/UpdateQuoteError.cs` |
| `ValidationExceptionModel` | `src/AmazonOutposts/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOutposts/Models/AccessDeniedException.cs` |
| `NotFoundException` | `src/AmazonOutposts/Models/NotFoundException.cs` |
| `InternalServerException` | `src/AmazonOutposts/Models/InternalServerException.cs` |

