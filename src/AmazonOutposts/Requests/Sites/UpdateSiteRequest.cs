using AmazonOutposts.Models;

namespace AmazonOutposts.Requests.Sites;

/// <summary>
/// The inputs of the UpdateSite operation.
/// </summary>
public sealed record UpdateSiteRequest
{
    /// <summary>
    /// The ID or the Amazon Resource Name (ARN) of the site.
    /// </summary>
    public required string SiteId { get; init; }

    public SitesRequestUpdateSite? Body { get; init; }
}
