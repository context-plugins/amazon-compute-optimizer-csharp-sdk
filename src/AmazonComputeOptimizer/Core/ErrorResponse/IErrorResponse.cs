using System.Threading;
using System.Threading.Tasks;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
