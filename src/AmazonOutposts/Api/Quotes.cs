using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonOutposts.Core;
using AmazonOutposts.Core.Exceptions;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Core.Request;
using AmazonOutposts.Core.Response;
using AmazonOutposts.Errors;
using AmazonOutposts.Models;
using AmazonOutposts.Requests.Quotes;

namespace AmazonOutposts.Api;

public sealed class Quotes
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Quotes(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Quote
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateQuoteOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateQuoteError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a quote for an Outpost. A quote provides pricing and configuration options based on the requested capacity. You can optionally associate the quote with an existing Outpost or create a standalone quote by specifying only the country code and requested capacities.
    /// </remarks>
    public Task<CreateQuoteOutput> CreateQuote(CreateQuoteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/quotes"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateQuoteOutput>(),
            CreateQuoteError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Quote
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteQuoteError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified quote.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteQuote(DeleteQuoteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/quotes/{QuoteIdentifier}"),
            [new TemplateParam("QuoteIdentifier", request.QuoteIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteQuoteError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Quote
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetQuoteOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetQuoteError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about the specified quote.
    /// </remarks>
    public Task<GetQuoteOutput> GetQuote(GetQuoteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/quotes/{QuoteIdentifier}"),
            [new TemplateParam("QuoteIdentifier", request.QuoteIdentifier)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetQuoteOutput>(),
            GetQuoteError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Quotes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListQuotesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListQuotesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the quotes for your Amazon Web Services account.
    /// </remarks>
    public Task<ListQuotesOutput> ListQuotes(ListQuotesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/quotes"),
            [],
            [new Param("NextToken", request.NextToken), new Param("MaxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListQuotesOutput>(),
            ListQuotesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Quote
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateQuoteOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateQuoteError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the specified quote. You can modify the requested capacities, constraints, payment options, payment terms, or Outpost association.
    /// </remarks>
    public Task<UpdateQuoteOutput> UpdateQuote(UpdateQuoteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/quotes/{QuoteIdentifier}"),
            [new TemplateParam("QuoteIdentifier", request.QuoteIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateQuoteOutput>(),
            UpdateQuoteError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
