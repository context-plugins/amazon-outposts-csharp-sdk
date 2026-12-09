using AmazonOutposts.Models;

namespace AmazonOutposts.Requests.Sites;

/// <summary>
/// The inputs of the UpdateSiteRackPhysicalProperties operation.
/// </summary>
public sealed record UpdateSiteRackPhysicalPropertiesRequest
{
    /// <summary>
    /// The ID or the Amazon Resource Name (ARN) of the site.
    /// </summary>
    public required string SiteId { get; init; }

    public SitesRackPhysicalPropertiesRequest? Body { get; init; }
}
