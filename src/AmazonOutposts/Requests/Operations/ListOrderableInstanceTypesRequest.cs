using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Requests.Operations;

/// <summary>
/// The inputs of the ListOrderableInstanceTypes operation.
/// </summary>
public sealed record ListOrderableInstanceTypesRequest
{
    /// <summary>
    /// Filters the results by Outpost generation. Specify GENERATION_1 for first-generation rack deployments or GENERATION_2 for second-generation rack deployments.
    /// </summary>
    public OutpostGenerationFilter? OutpostGenerationFilter { get; init; }

    /// <summary>
    /// The maximum page size.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token.
    /// </summary>
    public string? NextToken { get; init; }
}
