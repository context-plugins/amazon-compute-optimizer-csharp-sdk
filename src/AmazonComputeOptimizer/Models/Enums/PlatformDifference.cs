using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PlatformDifference>))]
public sealed class PlatformDifference : OpenStringEnum<PlatformDifference>
{
    private PlatformDifference(string value) : base(value)
    {
    }

    public static readonly PlatformDifference Hypervisor = new("Hypervisor");

    public static readonly PlatformDifference NetworkInterface = new("NetworkInterface");

    public static readonly PlatformDifference StorageInterface = new("StorageInterface");

    public static readonly PlatformDifference InstanceStoreAvailability = new("InstanceStoreAvailability");

    public static readonly PlatformDifference VirtualizationType = new("VirtualizationType");

    public static readonly PlatformDifference Architecture = new("Architecture");

    public TResult Match<TResult>(Func<TResult> onHypervisor,
        Func<TResult> onNetworkInterface,
        Func<TResult> onStorageInterface,
        Func<TResult> onInstanceStoreAvailability,
        Func<TResult> onVirtualizationType,
        Func<TResult> onArchitecture,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hypervisor => onHypervisor(),
            _ when this == NetworkInterface => onNetworkInterface(),
            _ when this == StorageInterface => onStorageInterface(),
            _ when this == InstanceStoreAvailability => onInstanceStoreAvailability(),
            _ when this == VirtualizationType => onVirtualizationType(),
            _ when this == Architecture => onArchitecture(),
            _ => otherwise(Value)
        };

    public void Match(Action onHypervisor,
        Action onNetworkInterface,
        Action onStorageInterface,
        Action onInstanceStoreAvailability,
        Action onVirtualizationType,
        Action onArchitecture,
        Action<string> otherwise)
    {
        if (this == Hypervisor) onHypervisor();
        else if (this == NetworkInterface) onNetworkInterface();
        else if (this == StorageInterface) onStorageInterface();
        else if (this == InstanceStoreAvailability) onInstanceStoreAvailability();
        else if (this == VirtualizationType) onVirtualizationType();
        else if (this == Architecture) onArchitecture();
        else otherwise(Value);
    }
}
