using System.Threading;
using System.Threading.Tasks;
using AmazonOutposts.Core.Models;

namespace AmazonOutposts.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
