using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The license type associated with the instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LicenseModel>))]
public sealed class LicenseModel : OpenStringEnum<LicenseModel>
{
    private LicenseModel(string value) : base(value)
    {
    }

    public static readonly LicenseModel LicenseIncluded = new("LicenseIncluded");

    public static readonly LicenseModel BringYourOwnLicense = new("BringYourOwnLicense");

    public TResult Match<TResult>(Func<TResult> onLicenseIncluded,
        Func<TResult> onBringYourOwnLicense,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LicenseIncluded => onLicenseIncluded(),
            _ when this == BringYourOwnLicense => onBringYourOwnLicense(),
            _ => otherwise(Value)
        };

    public void Match(Action onLicenseIncluded, Action onBringYourOwnLicense, Action<string> otherwise)
    {
        if (this == LicenseIncluded) onLicenseIncluded();
        else if (this == BringYourOwnLicense) onBringYourOwnLicense();
        else otherwise(Value);
    }
}
