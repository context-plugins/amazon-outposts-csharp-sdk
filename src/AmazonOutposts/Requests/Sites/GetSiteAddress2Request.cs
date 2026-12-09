using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Requests.Sites;

/// <summary>
/// The inputs of the GetSiteAddress2 operation.
/// </summary>
public sealed record GetSiteAddress2Request
{
    /// <summary>
    /// The ID or the Amazon Resource Name (ARN) of the site.
    /// </summary>
    public required string SiteId { get; init; }

    /// <summary>
    /// The type of the address you request.
    /// </summary>
    public required AddressTypeGetSiteAddress AddressType { get; init; }
}
