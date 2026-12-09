using AmazonOutposts.Models;

namespace AmazonOutposts.Requests.Sites;

/// <summary>
/// The inputs of the CreateSite operation.
/// </summary>
public sealed record CreateSiteRequest
{
    public SitesRequest? Body { get; init; }
}
