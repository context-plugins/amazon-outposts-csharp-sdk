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
using AmazonOutposts.Requests.Capacity;

namespace AmazonOutposts.Api;

public sealed class Capacity
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Capacity(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Cancel Capacity Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelCapacityTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels the capacity task.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> CancelCapacityTask(CancelCapacityTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/outposts/{OutpostIdentifier}/capacity/{CapacityTaskId}"),
            [
                new TemplateParam("CapacityTaskId", request.CapacityTaskId),
                new TemplateParam("OutpostIdentifier", request.OutpostIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CancelCapacityTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Capacity Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCapacityTaskOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCapacityTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets details of the specified capacity task.
    /// </remarks>
    public Task<GetCapacityTaskOutput> GetCapacityTask(GetCapacityTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/outposts/{OutpostIdentifier}/capacity/{CapacityTaskId}"),
            [
                new TemplateParam("CapacityTaskId", request.CapacityTaskId),
                new TemplateParam("OutpostIdentifier", request.OutpostIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCapacityTaskOutput>(),
            GetCapacityTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Capacity Tasks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCapacityTasksOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCapacityTasksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the capacity tasks for your Amazon Web Services account. Use filters to return specific results. If you specify multiple filters, the results include only the resources that match all of the specified filters. For a filter where you can specify multiple values, the results include items that match any of the values that you specify for the filter.
    /// </remarks>
    public Task<ListCapacityTasksOutput> ListCapacityTasks(ListCapacityTasksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/capacity/tasks"),
            [],
            [
                new Param("OutpostIdentifierFilter", request.OutpostIdentifierFilter),
                new Param("MaxResults", request.MaxResults),
                new Param("NextToken", request.NextToken),
                new Param("CapacityTaskStatusFilter", request.CapacityTaskStatusFilter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCapacityTasksOutput>(),
            ListCapacityTasksError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Capacity Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartCapacityTaskOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartCapacityTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts the specified capacity task. You can have one active capacity task for each order and each Outpost.
    /// </remarks>
    public Task<StartCapacityTaskOutput> StartCapacityTask(StartCapacityTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/outposts/{OutpostIdentifier}/capacity"),
            [new TemplateParam("OutpostIdentifier", request.OutpostIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartCapacityTaskOutput>(),
            StartCapacityTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
