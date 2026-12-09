namespace AmazonOutposts.Requests.Sites;

/// <summary>
/// The inputs of the DeleteSite operation.
/// </summary>
public sealed record DeleteSiteRequest
{
    /// <summary>
    /// The ID or the Amazon Resource Name (ARN) of the site.
    /// </summary>
    public required string SiteId { get; init; }
}
