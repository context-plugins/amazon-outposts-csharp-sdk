using AmazonOutposts.Models;

namespace AmazonOutposts.Requests.Sites;

/// <summary>
/// The inputs of the UpdateSiteAddress operation.
/// </summary>
public sealed record UpdateSiteAddressRequest
{
    /// <summary>
    /// The ID or the Amazon Resource Name (ARN) of the site.
    /// </summary>
    public required string SiteId { get; init; }

    public SitesAddressRequest? Body { get; init; }
}
