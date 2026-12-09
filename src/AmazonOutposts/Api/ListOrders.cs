using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonOutposts.Core;
using AmazonOutposts.Core.Exceptions;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Core.Request;
using AmazonOutposts.Core.Response;
using AmazonOutposts.Errors;
using AmazonOutposts.Models;
using AmazonOutposts.Requests.ListOrders;

namespace AmazonOutposts.Api;

public sealed class ListOrders
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ListOrders(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Orders
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListOrdersOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListOrdersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the Outpost orders for your Amazon Web Services account.
    /// </remarks>
    public Task<ListOrdersOutput> ListOrdersInvoke(ListOrdersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/list-orders"),
            [],
            [
                new Param("OutpostIdentifierFilter", request.OutpostIdentifierFilter),
                new Param("NextToken", request.NextToken),
                new Param("MaxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListOrdersOutput>(),
            ListOrdersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
