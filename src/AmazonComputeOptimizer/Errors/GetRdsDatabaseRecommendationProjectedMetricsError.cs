using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonComputeOptimizer.Core.ErrorResponse;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Errors;

public sealed class GetRdsDatabaseRecommendationProjectedMetricsError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetRdsDatabaseRecommendationProjectedMetricsError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetRdsDatabaseRecommendationProjectedMetricsError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static GetRdsDatabaseRecommendationProjectedMetricsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(GetRdsDatabaseRecommendationProjectedMetricsError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(GetRdsDatabaseRecommendationProjectedMetricsError)} holds no value.");
    }

    private static Task<GetRdsDatabaseRecommendationProjectedMetricsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 403 or 404 or 429 or 500 or 503 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetRdsDatabaseRecommendationProjectedMetricsError> Response { get; } = new(Create);
}
