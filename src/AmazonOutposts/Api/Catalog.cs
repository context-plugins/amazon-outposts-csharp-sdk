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
using AmazonOutposts.Requests.Catalog;

namespace AmazonOutposts.Api;

public sealed class Catalog
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Catalog(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Catalog Item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCatalogItemOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCatalogItemError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about the specified catalog item.
    /// </remarks>
    public Task<GetCatalogItemOutput> GetCatalogItem(GetCatalogItemRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/catalog/item/{CatalogItemId}"),
            [new TemplateParam("CatalogItemId", request.CatalogItemId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCatalogItemOutput>(),
            GetCatalogItemError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Catalog Items
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCatalogItemsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCatalogItemsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the items in the catalog. Use filters to return specific results. If you specify multiple filters, the results include only the resources that match all of the specified filters. For a filter where you can specify multiple values, the results include items that match any of the values that you specify for the filter.
    /// </remarks>
    public Task<ListCatalogItemsOutput> ListCatalogItems(ListCatalogItemsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/catalog/items"),
            [],
            [
                new Param("NextToken", request.NextToken),
                new Param("MaxResults", request.MaxResults),
                new Param("ItemClassFilter", request.ItemClassFilter),
                new Param("SupportedStorageFilter", request.SupportedStorageFilter),
                new Param("EC2FamilyFilter", request.Ec2FamilyFilter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCatalogItemsOutput>(),
            ListCatalogItemsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
