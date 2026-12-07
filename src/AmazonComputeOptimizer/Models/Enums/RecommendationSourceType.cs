using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The resource type of the recommendation source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RecommendationSourceType>))]
public sealed class RecommendationSourceType : OpenStringEnum<RecommendationSourceType>
{
    private RecommendationSourceType(string value) : base(value)
    {
    }

    public static readonly RecommendationSourceType Ec2Instance = new("Ec2Instance");

    public static readonly RecommendationSourceType AutoScalingGroup = new("AutoScalingGroup");

    public static readonly RecommendationSourceType EbsVolume = new("EbsVolume");

    public static readonly RecommendationSourceType LambdaFunction = new("LambdaFunction");

    public static readonly RecommendationSourceType EcsService = new("EcsService");

    public static readonly RecommendationSourceType License = new("License");

    public static readonly RecommendationSourceType RdsDbInstance = new("RdsDBInstance");

    public static readonly RecommendationSourceType RdsDbInstanceStorage = new("RdsDBInstanceStorage");

    public static readonly RecommendationSourceType AuroraDbClusterStorage = new("AuroraDBClusterStorage");

    public static readonly RecommendationSourceType NatGateway = new("NatGateway");

    public static readonly RecommendationSourceType DynamoDbTable = new("DynamoDBTable");

    public static readonly RecommendationSourceType ElastiCacheCluster = new("ElastiCacheCluster");

    public static readonly RecommendationSourceType MemoryDbCluster = new("MemoryDBCluster");

    public static readonly RecommendationSourceType DocumentDbCluster = new("DocumentDBCluster");

    public static readonly RecommendationSourceType WorkSpaces = new("WorkSpaces");

    public static readonly RecommendationSourceType SageMakerEndpoint = new("SageMakerEndpoint");

    public TResult Match<TResult>(Func<TResult> onEc2Instance,
        Func<TResult> onAutoScalingGroup,
        Func<TResult> onEbsVolume,
        Func<TResult> onLambdaFunction,
        Func<TResult> onEcsService,
        Func<TResult> onLicense,
        Func<TResult> onRdsDbInstance,
        Func<TResult> onRdsDbInstanceStorage,
        Func<TResult> onAuroraDbClusterStorage,
        Func<TResult> onNatGateway,
        Func<TResult> onDynamoDbTable,
        Func<TResult> onElastiCacheCluster,
        Func<TResult> onMemoryDbCluster,
        Func<TResult> onDocumentDbCluster,
        Func<TResult> onWorkSpaces,
        Func<TResult> onSageMakerEndpoint,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2Instance => onEc2Instance(),
            _ when this == AutoScalingGroup => onAutoScalingGroup(),
            _ when this == EbsVolume => onEbsVolume(),
            _ when this == LambdaFunction => onLambdaFunction(),
            _ when this == EcsService => onEcsService(),
            _ when this == License => onLicense(),
            _ when this == RdsDbInstance => onRdsDbInstance(),
            _ when this == RdsDbInstanceStorage => onRdsDbInstanceStorage(),
            _ when this == AuroraDbClusterStorage => onAuroraDbClusterStorage(),
            _ when this == NatGateway => onNatGateway(),
            _ when this == DynamoDbTable => onDynamoDbTable(),
            _ when this == ElastiCacheCluster => onElastiCacheCluster(),
            _ when this == MemoryDbCluster => onMemoryDbCluster(),
            _ when this == DocumentDbCluster => onDocumentDbCluster(),
            _ when this == WorkSpaces => onWorkSpaces(),
            _ when this == SageMakerEndpoint => onSageMakerEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2Instance,
        Action onAutoScalingGroup,
        Action onEbsVolume,
        Action onLambdaFunction,
        Action onEcsService,
        Action onLicense,
        Action onRdsDbInstance,
        Action onRdsDbInstanceStorage,
        Action onAuroraDbClusterStorage,
        Action onNatGateway,
        Action onDynamoDbTable,
        Action onElastiCacheCluster,
        Action onMemoryDbCluster,
        Action onDocumentDbCluster,
        Action onWorkSpaces,
        Action onSageMakerEndpoint,
        Action<string> otherwise)
    {
        if (this == Ec2Instance) onEc2Instance();
        else if (this == AutoScalingGroup) onAutoScalingGroup();
        else if (this == EbsVolume) onEbsVolume();
        else if (this == LambdaFunction) onLambdaFunction();
        else if (this == EcsService) onEcsService();
        else if (this == License) onLicense();
        else if (this == RdsDbInstance) onRdsDbInstance();
        else if (this == RdsDbInstanceStorage) onRdsDbInstanceStorage();
        else if (this == AuroraDbClusterStorage) onAuroraDbClusterStorage();
        else if (this == NatGateway) onNatGateway();
        else if (this == DynamoDbTable) onDynamoDbTable();
        else if (this == ElastiCacheCluster) onElastiCacheCluster();
        else if (this == MemoryDbCluster) onMemoryDbCluster();
        else if (this == DocumentDbCluster) onDocumentDbCluster();
        else if (this == WorkSpaces) onWorkSpaces();
        else if (this == SageMakerEndpoint) onSageMakerEndpoint();
        else otherwise(Value);
    }
}
