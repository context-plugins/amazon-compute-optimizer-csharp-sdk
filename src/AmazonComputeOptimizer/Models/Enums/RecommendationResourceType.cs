using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The resource type that the recommendation summary applies to.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RecommendationResourceType>))]
public sealed class RecommendationResourceType : OpenStringEnum<RecommendationResourceType>
{
    private RecommendationResourceType(string value) : base(value)
    {
    }

    public static readonly RecommendationResourceType Ec2Instance = new("Ec2Instance");

    public static readonly RecommendationResourceType AutoScalingGroup = new("AutoScalingGroup");

    public static readonly RecommendationResourceType EbsVolume = new("EbsVolume");

    public static readonly RecommendationResourceType LambdaFunction = new("LambdaFunction");

    public static readonly RecommendationResourceType EcsService = new("EcsService");

    public static readonly RecommendationResourceType License = new("License");

    public static readonly RecommendationResourceType RdsDbInstance = new("RdsDBInstance");

    public static readonly RecommendationResourceType RdsDbInstanceStorage = new("RdsDBInstanceStorage");

    public static readonly RecommendationResourceType AuroraDbClusterStorage = new("AuroraDBClusterStorage");

    public static readonly RecommendationResourceType NatGateway = new("NatGateway");

    public static readonly RecommendationResourceType DynamoDbTable = new("DynamoDBTable");

    public static readonly RecommendationResourceType ElastiCacheCluster = new("ElastiCacheCluster");

    public static readonly RecommendationResourceType MemoryDbCluster = new("MemoryDBCluster");

    public static readonly RecommendationResourceType DocumentDbCluster = new("DocumentDBCluster");

    public static readonly RecommendationResourceType WorkSpaces = new("WorkSpaces");

    public static readonly RecommendationResourceType SageMakerEndpoint = new("SageMakerEndpoint");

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
