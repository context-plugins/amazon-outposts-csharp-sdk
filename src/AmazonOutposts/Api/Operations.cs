using System;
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
using AmazonOutposts.Requests.Operations;

namespace AmazonOutposts.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Private Connectivity Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePrivateConnectivityConfigOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePrivateConnectivityConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates the private connectivity configuration for the specified Outpost. Private connectivity establishes a service link VPN connection between the Outpost and its home Amazon Web Services Region using a VPC and subnet that you specify, which allows the service link traffic to flow through your VPC and minimizes public internet exposure.
    /// </remarks>
    public Task<CreatePrivateConnectivityConfigOutput> CreatePrivateConnectivityConfig(CreatePrivateConnectivityConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/outposts/{OutpostId}/privateConnectivity"),
            [new TemplateParam("OutpostId", request.OutpostId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePrivateConnectivityConfigOutput>(),
            CreatePrivateConnectivityConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Renewal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateRenewalOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRenewalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a renewal contract for the specified Outpost.
    /// </remarks>
    public Task<CreateRenewalOutput> CreateRenewal(CreateRenewalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/renewals"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRenewalOutput>(),
            CreateRenewalError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Outpost Billing Information
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetOutpostBillingInformationOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetOutpostBillingInformationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets current and historical billing information about the specified Outpost.
    /// </remarks>
    public Task<GetOutpostBillingInformationOutput> GetOutpostBillingInformation(GetOutpostBillingInformationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/outpost/{OutpostIdentifier}/billing-information"),
            [new TemplateParam("OutpostIdentifier", request.OutpostIdentifier)],
            [new Param("NextToken", request.NextToken), new Param("MaxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetOutpostBillingInformationOutput>(),
            GetOutpostBillingInformationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Outpost Supported Instance Types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetOutpostSupportedInstanceTypesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetOutpostSupportedInstanceTypesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the instance types that an Outpost can support in InstanceTypeCapacity. This will generally include instance types that are not currently configured and therefore cannot be launched with the current Outpost capacity configuration.
    /// </remarks>
    public Task<GetOutpostSupportedInstanceTypesOutput> GetOutpostSupportedInstanceTypes(GetOutpostSupportedInstanceTypesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/outposts/{OutpostIdentifier}/supportedInstanceTypes"),
            [new TemplateParam("OutpostIdentifier", request.OutpostIdentifier)],
            [
                new Param("OrderId", request.OrderId),
                new Param("AssetId", request.AssetId),
                new Param("MaxResults", request.MaxResults),
                new Param("NextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetOutpostSupportedInstanceTypesOutput>(),
            GetOutpostSupportedInstanceTypesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Private Connectivity Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPrivateConnectivityConfigOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPrivateConnectivityConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the private connectivity configuration for the specified Outpost.
    /// </remarks>
    public Task<GetPrivateConnectivityConfigOutput> GetPrivateConnectivityConfig(GetPrivateConnectivityConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/outposts/{OutpostId}/privateConnectivity"),
            [new TemplateParam("OutpostId", request.OutpostId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPrivateConnectivityConfigOutput>(),
            GetPrivateConnectivityConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Renewal Pricing
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetRenewalPricingOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRenewalPricingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets all available renewal pricing options for the specified Outpost.
    /// </remarks>
    public Task<GetRenewalPricingOutput> GetRenewalPricing(GetRenewalPricingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/outpost/{OutpostIdentifier}/renewal-pricing"),
            [new TemplateParam("OutpostIdentifier", request.OutpostIdentifier)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRenewalPricingOutput>(),
            GetRenewalPricingError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="GetSiteAddressError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the site address of the specified site.
    /// </remarks>
    public Task<GetSiteAddressOutput> GetSiteAddress(GetSiteAddressRequest request,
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
            GetSiteAddressError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Asset Instances
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAssetInstancesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAssetInstancesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of Amazon EC2 instances, belonging to all accounts, running on the specified Outpost. Does not include Amazon EBS or Amazon S3 instances.
    /// </remarks>
    public Task<ListAssetInstancesOutput> ListAssetInstances(ListAssetInstancesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/outposts/{OutpostIdentifier}/assetInstances"),
            [new TemplateParam("OutpostIdentifier", request.OutpostIdentifier)],
            [
                new Param("AssetIdFilter", request.AssetIdFilter),
                new Param("InstanceTypeFilter", request.InstanceTypeFilter),
                new Param("AccountIdFilter", request.AccountIdFilter),
                new Param("AwsServiceFilter", request.AwsServiceFilter),
                new Param("MaxResults", request.MaxResults),
                new Param("NextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssetInstancesOutput>(),
            ListAssetInstancesError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListAssetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the hardware assets for the specified Outpost. Use filters to return specific results. If you specify multiple filters, the results include only the resources that match all of the specified filters. For a filter where you can specify multiple values, the results include items that match any of the values that you specify for the filter.
    /// </remarks>
    public Task<ListAssetsOutput> ListAssets(ListAssetsRequest request,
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
            ListAssetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Blocking Instances For Capacity Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListBlockingInstancesForCapacityTaskOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListBlockingInstancesForCapacityTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of Amazon EC2 instances running on the Outpost and belonging to the account that initiated the capacity task. Use this list to specify the instances you cannot stop to free up capacity to run the capacity task.
    /// </remarks>
    public Task<ListBlockingInstancesForCapacityTaskOutput> ListBlockingInstancesForCapacityTask(ListBlockingInstancesForCapacityTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/outposts/{OutpostIdentifier}/capacity/{CapacityTaskId}/blockingInstances"),
            [
                new TemplateParam("OutpostIdentifier", request.OutpostIdentifier),
                new TemplateParam("CapacityTaskId", request.CapacityTaskId),
            ],
            [new Param("MaxResults", request.MaxResults), new Param("NextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListBlockingInstancesForCapacityTaskOutput>(),
            ListBlockingInstancesForCapacityTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Orderable Instance Types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListOrderableInstanceTypesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListOrderableInstanceTypesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the instance types that can be ordered for an Outpost. You can filter the results by Outpost generation.
    /// </remarks>
    public Task<ListOrderableInstanceTypesOutput> ListOrderableInstanceTypes(ListOrderableInstanceTypesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/instanceTypes"),
            [],
            [
                new Param("OutpostGenerationFilter", request.OutpostGenerationFilter),
                new Param("MaxResults", request.MaxResults),
                new Param("NextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListOrderableInstanceTypesOutput>(),
            ListOrderableInstanceTypesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Outpost Decommission
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartOutpostDecommissionOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartOutpostDecommissionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts the decommission process to return the Outposts racks or servers.
    /// </remarks>
    public Task<StartOutpostDecommissionOutput> StartOutpostDecommission(StartOutpostDecommissionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/outposts/{OutpostIdentifier}/decommission"),
            [new TemplateParam("OutpostIdentifier", request.OutpostIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartOutpostDecommissionOutput>(),
            StartOutpostDecommissionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
