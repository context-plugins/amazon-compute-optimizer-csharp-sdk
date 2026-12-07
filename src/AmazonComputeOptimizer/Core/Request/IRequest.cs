using System.Net.Http;

namespace AmazonComputeOptimizer.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
