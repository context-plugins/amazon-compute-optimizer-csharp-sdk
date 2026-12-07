using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The edition of the license for the application that runs on the instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LicenseEdition>))]
public sealed class LicenseEdition : OpenStringEnum<LicenseEdition>
{
    private LicenseEdition(string value) : base(value)
    {
    }

    public static readonly LicenseEdition Enterprise = new("Enterprise");

    public static readonly LicenseEdition Standard = new("Standard");

    public static readonly LicenseEdition Free = new("Free");

    public static readonly LicenseEdition NoLicenseEditionFound = new("NoLicenseEditionFound");

    public TResult Match<TResult>(Func<TResult> onEnterprise,
        Func<TResult> onStandard,
        Func<TResult> onFree,
        Func<TResult> onNoLicenseEditionFound,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enterprise => onEnterprise(),
            _ when this == Standard => onStandard(),
            _ when this == Free => onFree(),
            _ when this == NoLicenseEditionFound => onNoLicenseEditionFound(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnterprise,
        Action onStandard,
        Action onFree,
        Action onNoLicenseEditionFound,
        Action<string> otherwise)
    {
        if (this == Enterprise) onEnterprise();
        else if (this == Standard) onStandard();
        else if (this == Free) onFree();
        else if (this == NoLicenseEditionFound) onNoLicenseEditionFound();
        else otherwise(Value);
    }
}
