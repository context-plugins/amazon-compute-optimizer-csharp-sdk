using AmazonComputeOptimizer.Core;
using AmazonComputeOptimizer.Core.Authentication;
using AmazonComputeOptimizer.Core.Authentication.ApiKey;

namespace AmazonComputeOptimizer;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonComputeOptimizerClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_COMPUTE_OPTIMIZER_SIGV4"));
    }
}
