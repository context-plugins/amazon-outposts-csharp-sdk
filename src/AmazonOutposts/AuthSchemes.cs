using AmazonOutposts.Core;
using AmazonOutposts.Core.Authentication;
using AmazonOutposts.Core.Authentication.ApiKey;

namespace AmazonOutposts;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonOutpostsClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_OUTPOSTS_SIGV4"));
    }
}
