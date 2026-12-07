using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The resource type of the exported recommendations.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeRecommendationExportJob>))]
public sealed class ResourceTypeRecommendationExportJob : OpenStringEnum<ResourceTypeRecommendationExportJob>
{
    private ResourceTypeRecommendationExportJob(string value) : base(value)
    {
    }

    public static readonly ResourceTypeRecommendationExportJob Ec2Instance = new("Ec2Instance");

    public static readonly ResourceTypeRecommendationExportJob AutoScalingGroup = new("AutoScalingGroup");

    public static readonly ResourceTypeRecommendationExportJob EbsVolume = new("EbsVolume");

    public static readonly ResourceTypeRecommendationExportJob LambdaFunction = new("LambdaFunction");

    public static readonly ResourceTypeRecommendationExportJob NotApplicable = new("NotApplicable");

    public static readonly ResourceTypeRecommendationExportJob EcsService = new("EcsService");

    public static readonly ResourceTypeRecommendationExportJob License = new("License");

    public static readonly ResourceTypeRecommendationExportJob RdsDbInstance = new("RdsDBInstance");

    public static readonly ResourceTypeRecommendationExportJob AuroraDbClusterStorage = new("AuroraDBClusterStorage");

    public static readonly ResourceTypeRecommendationExportJob Idle = new("Idle");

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
