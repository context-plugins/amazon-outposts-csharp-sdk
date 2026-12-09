using System.Net.Http;
using AmazonOutposts.Api;
using AmazonOutposts.Core;
using AmazonOutposts.Core.Configuration;
using AmazonOutposts.Core.Logging;
using AmazonOutposts.Core.Models;

namespace AmazonOutposts;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Outposts. 4 operation(s).
/// </summary>
public sealed class AmazonOutpostsClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonOutpostsClient(HttpClient httpClient, AmazonOutpostsClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonOutpostsClient/2019-12-03 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2019-12-03"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_OUTPOSTS_LOG"),
            "AmazonOutpostsClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Capacity Capacity => field ??= new Capacity(_rawClient, _server, _auth);

    public Catalog Catalog => field ??= new Catalog(_rawClient, _server, _auth);

    public Connections Connections => field ??= new Connections(_rawClient, _server, _auth);

    public ListOrders ListOrders => field ??= new ListOrders(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Orders Orders => field ??= new Orders(_rawClient, _server, _auth);

    public Outposts Outposts => field ??= new Outposts(_rawClient, _server, _auth);

    public Quotes Quotes => field ??= new Quotes(_rawClient, _server, _auth);

    public S3Outposts S3Outposts => field ??= new S3Outposts(_rawClient, _server, _auth);

    public Sites Sites => field ??= new Sites(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);
}
