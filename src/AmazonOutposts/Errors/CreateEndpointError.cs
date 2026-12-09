using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonOutposts.Core.ErrorResponse;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models;

namespace AmazonOutposts.Errors;

public sealed class CreateEndpointError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<OutpostOfflineException> _outpostOfflineExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<S3OutpostsConflictException> _s3OutpostsConflictExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private CreateEndpointError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<InternalServerException> internalServerExceptionValue,
        Optional<OutpostOfflineException> outpostOfflineExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<S3OutpostsConflictException> s3OutpostsConflictExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _internalServerExceptionValue = internalServerExceptionValue;
        _outpostOfflineExceptionValue = outpostOfflineExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _s3OutpostsConflictExceptionValue = s3OutpostsConflictExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static CreateEndpointError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default, default);

    private static CreateEndpointError AsInternalServerException(InternalServerException value) =>
        new(default, Optional<InternalServerException>.Some(value), default, default, default, default, default);

    private static CreateEndpointError AsOutpostOfflineException(OutpostOfflineException value) =>
        new(default, default, Optional<OutpostOfflineException>.Some(value), default, default, default, default);

    private static CreateEndpointError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, Optional<ResourceNotFoundException>.Some(value), default, default, default);

    private static CreateEndpointError AsS3OutpostsConflictException(S3OutpostsConflictException value) =>
        new(default, default, default, default, Optional<S3OutpostsConflictException>.Some(value), default, default);

    private static CreateEndpointError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static CreateEndpointError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public bool TryGetOutpostOfflineException([NotNullWhen(true)] out OutpostOfflineException? value) =>
        _outpostOfflineExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetS3OutpostsConflictException([NotNullWhen(true)] out S3OutpostsConflictException? value) =>
        _s3OutpostsConflictExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<InternalServerException, TResult> onInternalServerException,
        Func<OutpostOfflineException, TResult> onOutpostOfflineException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<S3OutpostsConflictException, TResult> onS3OutpostsConflictException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetOutpostOfflineException(out var outpostOfflineExceptionValue) => onOutpostOfflineException(
                outpostOfflineExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetS3OutpostsConflictException(
                out var s3OutpostsConflictExceptionValue) => onS3OutpostsConflictException(
                s3OutpostsConflictExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateEndpointError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<InternalServerException> onInternalServerException,
        Action<OutpostOfflineException> onOutpostOfflineException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<S3OutpostsConflictException> onS3OutpostsConflictException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetOutpostOfflineException(out var outpostOfflineExceptionValue)) onOutpostOfflineException(
            outpostOfflineExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetS3OutpostsConflictException(
            out var s3OutpostsConflictExceptionValue)) onS3OutpostsConflictException(s3OutpostsConflictExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateEndpointError)} holds no value.");
    }

    private static Task<CreateEndpointError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<OutpostOfflineException>().As(AsOutpostOfflineException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<S3OutpostsConflictException>().As(AsS3OutpostsConflictException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateEndpointError> Response { get; } = new(Create);
}
