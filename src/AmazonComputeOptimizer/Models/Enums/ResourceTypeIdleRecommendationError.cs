using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The type of resource associated with the error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeIdleRecommendationError>))]
public sealed class ResourceTypeIdleRecommendationError : OpenStringEnum<ResourceTypeIdleRecommendationError>
{
    private ResourceTypeIdleRecommendationError(string value) : base(value)
    {
    }

    public static readonly ResourceTypeIdleRecommendationError Ec2Instance = new("EC2Instance");

    public static readonly ResourceTypeIdleRecommendationError AutoScalingGroup = new("AutoScalingGroup");

    public static readonly ResourceTypeIdleRecommendationError EbsVolume = new("EBSVolume");

    public static readonly ResourceTypeIdleRecommendationError EcsService = new("ECSService");

    public static readonly ResourceTypeIdleRecommendationError RdsdbInstance = new("RDSDBInstance");

    public static readonly ResourceTypeIdleRecommendationError NatGateway = new("NatGateway");

    public static readonly ResourceTypeIdleRecommendationError DynamoDbTable = new("DynamoDBTable");

    public static readonly ResourceTypeIdleRecommendationError ElastiCacheCluster = new("ElastiCacheCluster");

    public static readonly ResourceTypeIdleRecommendationError MemoryDbCluster = new("MemoryDBCluster");

    public static readonly ResourceTypeIdleRecommendationError DocumentDbCluster = new("DocumentDBCluster");

    public static readonly ResourceTypeIdleRecommendationError WorkSpaces = new("WorkSpaces");

    public static readonly ResourceTypeIdleRecommendationError SageMakerEndpoint = new("SageMakerEndpoint");

    public TResult Match<TResult>(Func<TResult> onEc2Instance,
        Func<TResult> onAutoScalingGroup,
        Func<TResult> onEbsVolume,
        Func<TResult> onEcsService,
        Func<TResult> onRdsdbInstance,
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
            _ when this == EcsService => onEcsService(),
            _ when this == RdsdbInstance => onRdsdbInstance(),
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
        Action onEcsService,
        Action onRdsdbInstance,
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
        else if (this == EcsService) onEcsService();
        else if (this == RdsdbInstance) onRdsdbInstance();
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
