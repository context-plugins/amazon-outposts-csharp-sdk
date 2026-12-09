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
using AmazonOutposts.Requests.Outposts;

namespace AmazonOutposts.Api;

public sealed class Outposts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Outposts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Outpost
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateOutpostOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateOutpostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an Outpost. You can specify either an Availability one or an AZ ID.
    /// </remarks>
    public Task<CreateOutpostOutput> CreateOutpost(CreateOutpostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/outposts"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateOutpostOutput>(),
            CreateOutpostError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Outpost
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteOutpostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified Outpost.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteOutpost(DeleteOutpostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/outposts/{OutpostId}"),
            [new TemplateParam("OutpostId", request.OutpostId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteOutpostError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Outpost
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetOutpostOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetOutpostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about the specified Outpost.
    /// </remarks>
    public Task<GetOutpostOutput> GetOutpost(GetOutpostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/outposts/{OutpostId}"),
            [new TemplateParam("OutpostId", request.OutpostId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetOutpostOutput>(),
            GetOutpostError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Outpost Instance Types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetOutpostInstanceTypesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetOutpostInstanceTypesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the instance types for the specified Outpost.
    /// </remarks>
    public Task<GetOutpostInstanceTypesOutput> GetOutpostInstanceTypes(GetOutpostInstanceTypesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/outposts/{OutpostId}/instanceTypes"),
            [new TemplateParam("OutpostId", request.OutpostId)],
            [new Param("NextToken", request.NextToken), new Param("MaxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetOutpostInstanceTypesOutput>(),
            GetOutpostInstanceTypesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Assets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAssetsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAssets2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the hardware assets for the specified Outpost. Use filters to return specific results. If you specify multiple filters, the results include only the resources that match all of the specified filters. For a filter where you can specify multiple values, the results include items that match any of the values that you specify for the filter.
    /// </remarks>
    public Task<ListAssetsOutput> ListAssets2(ListAssets2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/outposts/{OutpostIdentifier}/assets"),
            [new TemplateParam("OutpostIdentifier", request.OutpostIdentifier)],
            [
                new Param("HostIdFilter", request.HostIdFilter),
                new Param("MaxResults", request.MaxResults),
                new Param("NextToken", request.NextToken),
                new Param("StatusFilter", request.StatusFilter),
                new Param("AssetTypeFilter", request.AssetTypeFilter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssetsOutput>(),
            ListAssets2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Outposts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListOutpostsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListOutpostsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the Outposts for your Amazon Web Services account. Use filters to return specific results. If you specify multiple filters, the results include only the resources that match all of the specified filters. For a filter where you can specify multiple values, the results include items that match any of the values that you specify for the filter.
    /// </remarks>
    public Task<ListOutpostsOutput> ListOutposts(ListOutpostsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/outposts"),
            [],
            [
                new Param("NextToken", request.NextToken),
                new Param("MaxResults", request.MaxResults),
                new Param("LifeCycleStatusFilter", request.LifeCycleStatusFilter),
                new Param("AvailabilityZoneFilter", request.AvailabilityZoneFilter),
                new Param("AvailabilityZoneIdFilter", request.AvailabilityZoneIdFilter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListOutpostsOutput>(),
            ListOutpostsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Outpost
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateOutpostOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateOutpostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an Outpost.
    /// </remarks>
    public Task<UpdateOutpostOutput> UpdateOutpost(UpdateOutpostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/outposts/{OutpostId}"),
            [new TemplateParam("OutpostId", request.OutpostId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateOutpostOutput>(),
            UpdateOutpostError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
