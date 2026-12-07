using AmazonComputeOptimizer.Servers;

namespace AmazonComputeOptimizer;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAwsComputeOptimizerAwsComputeOptimizerApiOptions DefaultAwsComputeOptimizerAwsComputeOptimizerApi { get; set; } = new();
}
