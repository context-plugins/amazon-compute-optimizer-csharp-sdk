using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The target resource type of the recommendation preference to delete. The Ec2Instance option encompasses standalone instances and instances that are part of Auto Scaling groups. The AutoScalingGroup option encompasses only instances that are part of an Auto Scaling group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeAwsComputeOptimizerAwsComputeOptimizerApi>))]
public sealed class ResourceTypeAwsComputeOptimizerAwsComputeOptimizerApi : OpenStringEnum<ResourceTypeAwsComputeOptimizerAwsComputeOptimizerApi>
{
    private ResourceTypeAwsComputeOptimizerAwsComputeOptimizerApi(string value) : base(value)
    {
    }

    public static readonly ResourceTypeAwsComputeOptimizerAwsComputeOptimizerApi Ec2Instance = new("Ec2Instance");

    public static readonly ResourceTypeAwsComputeOptimizerAwsComputeOptimizerApi AutoScalingGroup = new(
        "AutoScalingGroup");

    public static readonly ResourceTypeAwsComputeOptimizerAwsComputeOptimizerApi EbsVolume = new("EbsVolume");

    public static readonly ResourceTypeAwsComputeOptimizerAwsComputeOptimizerApi LambdaFunction = new("LambdaFunction");

    public static readonly ResourceTypeAwsComputeOptimizerAwsComputeOptimizerApi NotApplicable = new("NotApplicable");

    public static readonly ResourceTypeAwsComputeOptimizerAwsComputeOptimizerApi EcsService = new("EcsService");

    public static readonly ResourceTypeAwsComputeOptimizerAwsComputeOptimizerApi License = new("License");

    public static readonly ResourceTypeAwsComputeOptimizerAwsComputeOptimizerApi RdsDbInstance = new("RdsDBInstance");

    public static readonly ResourceTypeAwsComputeOptimizerAwsComputeOptimizerApi AuroraDbClusterStorage = new(
        "AuroraDBClusterStorage");

    public static readonly ResourceTypeAwsComputeOptimizerAwsComputeOptimizerApi Idle = new("Idle");

    public TResult Match<TResult>(Func<TResult> onEc2Instance,
        Func<TResult> onAutoScalingGroup,
        Func<TResult> onEbsVolume,
        Func<TResult> onLambdaFunction,
        Func<TResult> onNotApplicable,
        Func<TResult> onEcsService,
        Func<TResult> onLicense,
        Func<TResult> onRdsDbInstance,
        Func<TResult> onAuroraDbClusterStorage,
        Func<TResult> onIdle,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2Instance => onEc2Instance(),
            _ when this == AutoScalingGroup => onAutoScalingGroup(),
            _ when this == EbsVolume => onEbsVolume(),
            _ when this == LambdaFunction => onLambdaFunction(),
            _ when this == NotApplicable => onNotApplicable(),
            _ when this == EcsService => onEcsService(),
            _ when this == License => onLicense(),
            _ when this == RdsDbInstance => onRdsDbInstance(),
            _ when this == AuroraDbClusterStorage => onAuroraDbClusterStorage(),
            _ when this == Idle => onIdle(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2Instance,
        Action onAutoScalingGroup,
        Action onEbsVolume,
        Action onLambdaFunction,
        Action onNotApplicable,
        Action onEcsService,
        Action onLicense,
        Action onRdsDbInstance,
        Action onAuroraDbClusterStorage,
        Action onIdle,
        Action<string> otherwise)
    {
        if (this == Ec2Instance) onEc2Instance();
        else if (this == AutoScalingGroup) onAutoScalingGroup();
        else if (this == EbsVolume) onEbsVolume();
        else if (this == LambdaFunction) onLambdaFunction();
        else if (this == NotApplicable) onNotApplicable();
        else if (this == EcsService) onEcsService();
        else if (this == License) onLicense();
        else if (this == RdsDbInstance) onRdsDbInstance();
        else if (this == AuroraDbClusterStorage) onAuroraDbClusterStorage();
        else if (this == Idle) onIdle();
        else otherwise(Value);
    }
}
