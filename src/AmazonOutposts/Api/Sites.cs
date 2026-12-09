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
using AmazonOutposts.Requests.Sites;

namespace AmazonOutposts.Api;

public sealed class Sites
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Sites(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Site
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateSiteOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSiteError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a site for an Outpost.
    /// </remarks>
    public Task<CreateSiteOutput> CreateSite(CreateSiteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sites"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSiteOutput>(),
            CreateSiteError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Site
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteSiteError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified site.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteSite(DeleteSiteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sites/{SiteId}"),
            [new TemplateParam("SiteId", request.SiteId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteSiteError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Site
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSiteOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSiteError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about the specified Outpost site.
    /// </remarks>
    public Task<GetSiteOutput> GetSite(GetSiteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sites/{SiteId}"),
            [new TemplateParam("SiteId", request.SiteId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSiteOutput>(),
            GetSiteError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Site Address
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSiteAddressOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSiteAddress2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the site address of the specified site.
    /// </remarks>
    public Task<GetSiteAddressOutput> GetSiteAddress2(GetSiteAddress2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sites/{SiteId}/address"),
            [new TemplateParam("SiteId", request.SiteId)],
            [new Param("AddressType", request.AddressType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSiteAddressOutput>(),
            GetSiteAddress2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Sites
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSitesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSitesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the Outpost sites for your Amazon Web Services account. Use filters to return specific results. Use filters to return specific results. If you specify multiple filters, the results include only the resources that match all of the specified filters. For a filter where you can specify multiple values, the results include items that match any of the values that you specify for the filter.
    /// </remarks>
    public Task<ListSitesOutput> ListSites(ListSitesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sites"),
            [],
            [
                new Param("NextToken", request.NextToken),
                new Param("MaxResults", request.MaxResults),
                new Param("OperatingAddressCountryCodeFilter", request.OperatingAddressCountryCodeFilter),
                new Param("OperatingAddressStateOrRegionFilter", request.OperatingAddressStateOrRegionFilter),
                new Param("OperatingAddressCityFilter", request.OperatingAddressCityFilter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSitesOutput>(),
            ListSitesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Site
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateSiteOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateSiteError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the specified site.
    /// </remarks>
    public Task<UpdateSiteOutput> UpdateSite(UpdateSiteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sites/{SiteId}"),
            [new TemplateParam("SiteId", request.SiteId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateSiteOutput>(),
            UpdateSiteError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Site Address
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateSiteAddressOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateSiteAddressError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the address of the specified site. You can't update a site address if there is an order in progress. You must wait for the order to complete or cancel the order. You can update the operating address before you place an order at the site, or after all Outposts that belong to the site have been deactivated.
    /// </remarks>
    public Task<UpdateSiteAddressOutput> UpdateSiteAddress(UpdateSiteAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sites/{SiteId}/address"),
            [new TemplateParam("SiteId", request.SiteId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateSiteAddressOutput>(),
            UpdateSiteAddressError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Site Rack Physical Properties
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateSiteRackPhysicalPropertiesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateSiteRackPhysicalPropertiesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update the physical and logistical details for a rack at a site. For more information about hardware requirements for racks, see Network readiness checklist in the Amazon Web Services Outposts User Guide. To update a rack at a site with an order of IN_PROGRESS, you must wait for the order to complete or cancel the order.
    /// </remarks>
    public Task<UpdateSiteRackPhysicalPropertiesOutput> UpdateSiteRackPhysicalProperties(UpdateSiteRackPhysicalPropertiesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sites/{SiteId}/rackPhysicalProperties"),
            [new TemplateParam("SiteId", request.SiteId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateSiteRackPhysicalPropertiesOutput>(),
            UpdateSiteRackPhysicalPropertiesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
