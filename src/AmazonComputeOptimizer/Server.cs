using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Servers;

namespace AmazonComputeOptimizer;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate DefaultAwsComputeOptimizerAwsComputeOptimizerApi(string path) =>
        _options.DefaultAwsComputeOptimizerAwsComputeOptimizerApi.Resolve(_environment, path);
}
