using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonComputeOptimizer.Core.ErrorResponse;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Errors;

public sealed class ExportLambdaFunctionRecommendationsError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ExportLambdaFunctionRecommendationsError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ExportLambdaFunctionRecommendationsError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ExportLambdaFunctionRecommendationsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(ExportLambdaFunctionRecommendationsError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ExportLambdaFunctionRecommendationsError)} holds no value.");
    }

    private static Task<ExportLambdaFunctionRecommendationsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 403 or 429 or 500 or 503 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ExportLambdaFunctionRecommendationsError> Response { get; } = new(Create);
}
