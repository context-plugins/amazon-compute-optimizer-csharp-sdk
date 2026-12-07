using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InferredWorkloadTypesAmazonEmr>))]
public sealed class InferredWorkloadTypesAmazonEmr : OpenStringEnum<InferredWorkloadTypesAmazonEmr>
{
    private InferredWorkloadTypesAmazonEmr(string value) : base(value)
    {
    }

    public static readonly InferredWorkloadTypesAmazonEmr AmazonEmr = new("AmazonEmr");

    public static readonly InferredWorkloadTypesAmazonEmr ApacheCassandra = new("ApacheCassandra");

    public static readonly InferredWorkloadTypesAmazonEmr ApacheHadoop = new("ApacheHadoop");

    public static readonly InferredWorkloadTypesAmazonEmr Memcached = new("Memcached");

    public static readonly InferredWorkloadTypesAmazonEmr Nginx = new("Nginx");

    public static readonly InferredWorkloadTypesAmazonEmr PostgreSql = new("PostgreSql");

    public static readonly InferredWorkloadTypesAmazonEmr Redis = new("Redis");

    public static readonly InferredWorkloadTypesAmazonEmr Kafka = new("Kafka");

    public static readonly InferredWorkloadTypesAmazonEmr SqlServer = new("SQLServer");

    public TResult Match<TResult>(Func<TResult> onAmazonEmr,
        Func<TResult> onApacheCassandra,
        Func<TResult> onApacheHadoop,
        Func<TResult> onMemcached,
        Func<TResult> onNginx,
        Func<TResult> onPostgreSql,
        Func<TResult> onRedis,
        Func<TResult> onKafka,
        Func<TResult> onSqlServer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonEmr => onAmazonEmr(),
            _ when this == ApacheCassandra => onApacheCassandra(),
            _ when this == ApacheHadoop => onApacheHadoop(),
            _ when this == Memcached => onMemcached(),
            _ when this == Nginx => onNginx(),
            _ when this == PostgreSql => onPostgreSql(),
            _ when this == Redis => onRedis(),
            _ when this == Kafka => onKafka(),
            _ when this == SqlServer => onSqlServer(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEmr,
        Action onApacheCassandra,
        Action onApacheHadoop,
        Action onMemcached,
        Action onNginx,
        Action onPostgreSql,
        Action onRedis,
        Action onKafka,
        Action onSqlServer,
        Action<string> otherwise)
    {
        if (this == AmazonEmr) onAmazonEmr();
        else if (this == ApacheCassandra) onApacheCassandra();
        else if (this == ApacheHadoop) onApacheHadoop();
        else if (this == Memcached) onMemcached();
        else if (this == Nginx) onNginx();
        else if (this == PostgreSql) onPostgreSql();
        else if (this == Redis) onRedis();
        else if (this == Kafka) onKafka();
        else if (this == SqlServer) onSqlServer();
        else otherwise(Value);
    }
}
