using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The comparison operator used to evaluate the attribute against the specified values.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonEnum>))]
public sealed class ComparisonEnum : OpenStringEnum<ComparisonEnum>
{
    private ComparisonEnum(string value) : base(value)
    {
    }

    public static readonly ComparisonEnum StringEquals = new("StringEquals");

    public static readonly ComparisonEnum StringNotEquals = new("StringNotEquals");

    public static readonly ComparisonEnum StringEqualsIgnoreCase = new("StringEqualsIgnoreCase");

    public static readonly ComparisonEnum StringNotEqualsIgnoreCase = new("StringNotEqualsIgnoreCase");

    public static readonly ComparisonEnum StringLike = new("StringLike");

    public static readonly ComparisonEnum StringNotLike = new("StringNotLike");

    public static readonly ComparisonEnum NumericEquals = new("NumericEquals");

    public static readonly ComparisonEnum NumericNotEquals = new("NumericNotEquals");

    public static readonly ComparisonEnum NumericLessThan = new("NumericLessThan");

    public static readonly ComparisonEnum NumericLessThanEquals = new("NumericLessThanEquals");

    public static readonly ComparisonEnum NumericGreaterThan = new("NumericGreaterThan");

    public static readonly ComparisonEnum NumericGreaterThanEquals = new("NumericGreaterThanEquals");

    public static readonly ComparisonEnum StringEqualsIfExists = new("StringEqualsIfExists");

    public static readonly ComparisonEnum StringNotEqualsIfExists = new("StringNotEqualsIfExists");

    public static readonly ComparisonEnum StringEqualsIgnoreCaseIfExists = new("StringEqualsIgnoreCaseIfExists");

    public static readonly ComparisonEnum StringNotEqualsIgnoreCaseIfExists = new("StringNotEqualsIgnoreCaseIfExists");

    public static readonly ComparisonEnum StringLikeIfExists = new("StringLikeIfExists");

    public static readonly ComparisonEnum StringNotLikeIfExists = new("StringNotLikeIfExists");

    public static readonly ComparisonEnum NumericEqualsIfExists = new("NumericEqualsIfExists");

    public static readonly ComparisonEnum NumericNotEqualsIfExists = new("NumericNotEqualsIfExists");

    public static readonly ComparisonEnum NumericLessThanIfExists = new("NumericLessThanIfExists");

    public static readonly ComparisonEnum NumericLessThanEqualsIfExists = new("NumericLessThanEqualsIfExists");

    public static readonly ComparisonEnum NumericGreaterThanIfExists = new("NumericGreaterThanIfExists");

    public static readonly ComparisonEnum NumericGreaterThanEqualsIfExists = new("NumericGreaterThanEqualsIfExists");

    public TResult Match<TResult>(Func<TResult> onStringEquals,
        Func<TResult> onStringNotEquals,
        Func<TResult> onStringEqualsIgnoreCase,
        Func<TResult> onStringNotEqualsIgnoreCase,
        Func<TResult> onStringLike,
        Func<TResult> onStringNotLike,
        Func<TResult> onNumericEquals,
        Func<TResult> onNumericNotEquals,
        Func<TResult> onNumericLessThan,
        Func<TResult> onNumericLessThanEquals,
        Func<TResult> onNumericGreaterThan,
        Func<TResult> onNumericGreaterThanEquals,
        Func<TResult> onStringEqualsIfExists,
        Func<TResult> onStringNotEqualsIfExists,
        Func<TResult> onStringEqualsIgnoreCaseIfExists,
        Func<TResult> onStringNotEqualsIgnoreCaseIfExists,
        Func<TResult> onStringLikeIfExists,
        Func<TResult> onStringNotLikeIfExists,
        Func<TResult> onNumericEqualsIfExists,
        Func<TResult> onNumericNotEqualsIfExists,
        Func<TResult> onNumericLessThanIfExists,
        Func<TResult> onNumericLessThanEqualsIfExists,
        Func<TResult> onNumericGreaterThanIfExists,
        Func<TResult> onNumericGreaterThanEqualsIfExists,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StringEquals => onStringEquals(),
            _ when this == StringNotEquals => onStringNotEquals(),
            _ when this == StringEqualsIgnoreCase => onStringEqualsIgnoreCase(),
            _ when this == StringNotEqualsIgnoreCase => onStringNotEqualsIgnoreCase(),
            _ when this == StringLike => onStringLike(),
            _ when this == StringNotLike => onStringNotLike(),
            _ when this == NumericEquals => onNumericEquals(),
            _ when this == NumericNotEquals => onNumericNotEquals(),
            _ when this == NumericLessThan => onNumericLessThan(),
            _ when this == NumericLessThanEquals => onNumericLessThanEquals(),
            _ when this == NumericGreaterThan => onNumericGreaterThan(),
            _ when this == NumericGreaterThanEquals => onNumericGreaterThanEquals(),
            _ when this == StringEqualsIfExists => onStringEqualsIfExists(),
            _ when this == StringNotEqualsIfExists => onStringNotEqualsIfExists(),
            _ when this == StringEqualsIgnoreCaseIfExists => onStringEqualsIgnoreCaseIfExists(),
            _ when this == StringNotEqualsIgnoreCaseIfExists => onStringNotEqualsIgnoreCaseIfExists(),
            _ when this == StringLikeIfExists => onStringLikeIfExists(),
            _ when this == StringNotLikeIfExists => onStringNotLikeIfExists(),
            _ when this == NumericEqualsIfExists => onNumericEqualsIfExists(),
            _ when this == NumericNotEqualsIfExists => onNumericNotEqualsIfExists(),
            _ when this == NumericLessThanIfExists => onNumericLessThanIfExists(),
            _ when this == NumericLessThanEqualsIfExists => onNumericLessThanEqualsIfExists(),
            _ when this == NumericGreaterThanIfExists => onNumericGreaterThanIfExists(),
            _ when this == NumericGreaterThanEqualsIfExists => onNumericGreaterThanEqualsIfExists(),
            _ => otherwise(Value)
        };

    public void Match(Action onStringEquals,
        Action onStringNotEquals,
        Action onStringEqualsIgnoreCase,
        Action onStringNotEqualsIgnoreCase,
        Action onStringLike,
        Action onStringNotLike,
        Action onNumericEquals,
        Action onNumericNotEquals,
        Action onNumericLessThan,
        Action onNumericLessThanEquals,
        Action onNumericGreaterThan,
        Action onNumericGreaterThanEquals,
        Action onStringEqualsIfExists,
        Action onStringNotEqualsIfExists,
        Action onStringEqualsIgnoreCaseIfExists,
        Action onStringNotEqualsIgnoreCaseIfExists,
        Action onStringLikeIfExists,
        Action onStringNotLikeIfExists,
        Action onNumericEqualsIfExists,
        Action onNumericNotEqualsIfExists,
        Action onNumericLessThanIfExists,
        Action onNumericLessThanEqualsIfExists,
        Action onNumericGreaterThanIfExists,
        Action onNumericGreaterThanEqualsIfExists,
        Action<string> otherwise)
    {
        if (this == StringEquals) onStringEquals();
        else if (this == StringNotEquals) onStringNotEquals();
        else if (this == StringEqualsIgnoreCase) onStringEqualsIgnoreCase();
        else if (this == StringNotEqualsIgnoreCase) onStringNotEqualsIgnoreCase();
        else if (this == StringLike) onStringLike();
        else if (this == StringNotLike) onStringNotLike();
        else if (this == NumericEquals) onNumericEquals();
        else if (this == NumericNotEquals) onNumericNotEquals();
        else if (this == NumericLessThan) onNumericLessThan();
        else if (this == NumericLessThanEquals) onNumericLessThanEquals();
        else if (this == NumericGreaterThan) onNumericGreaterThan();
        else if (this == NumericGreaterThanEquals) onNumericGreaterThanEquals();
        else if (this == StringEqualsIfExists) onStringEqualsIfExists();
        else if (this == StringNotEqualsIfExists) onStringNotEqualsIfExists();
        else if (this == StringEqualsIgnoreCaseIfExists) onStringEqualsIgnoreCaseIfExists();
        else if (this == StringNotEqualsIgnoreCaseIfExists) onStringNotEqualsIgnoreCaseIfExists();
        else if (this == StringLikeIfExists) onStringLikeIfExists();
        else if (this == StringNotLikeIfExists) onStringNotLikeIfExists();
        else if (this == NumericEqualsIfExists) onNumericEqualsIfExists();
        else if (this == NumericNotEqualsIfExists) onNumericNotEqualsIfExists();
        else if (this == NumericLessThanIfExists) onNumericLessThanIfExists();
        else if (this == NumericLessThanEqualsIfExists) onNumericLessThanEqualsIfExists();
        else if (this == NumericGreaterThanIfExists) onNumericGreaterThanIfExists();
        else if (this == NumericGreaterThanEqualsIfExists) onNumericGreaterThanEqualsIfExists();
        else otherwise(Value);
    }
}
