using System.Net.Http;
using AmazonComputeOptimizer.Api;
using AmazonComputeOptimizer.Core;
using AmazonComputeOptimizer.Core.Configuration;
using AmazonComputeOptimizer.Core.Logging;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Compute Optimizer. 3 operation(s).
/// </summary>
public sealed class AmazonComputeOptimizerClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonComputeOptimizerClient(HttpClient httpClient, AmazonComputeOptimizerClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonComputeOptimizerClient/2019-11-01 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2019-11-01"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_COMPUTE_OPTIMIZER_LOG"),
            "AmazonComputeOptimizerClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Account Account => field ??= new Account(_rawClient, _server, _auth);

    public AutomationEventApi AutomationEventApi => field ??= new AutomationEventApi(_rawClient, _server, _auth);

    public AutomationRuleApi AutomationRuleApi => field ??= new AutomationRuleApi(_rawClient, _server, _auth);

    public AwsComputeOptimizer AwsComputeOptimizer => field ??= new AwsComputeOptimizer(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);
}
