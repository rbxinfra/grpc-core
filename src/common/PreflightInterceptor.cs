using grpc = Grpc.Core;
using grpc_interceptors = Grpc.Core.Interceptors;

namespace Roblox.Grpc.Common.Interceptors;

using System;

/// <summary>
/// Implementation of <see cref="grpc_interceptors::Interceptor"/> to handle preflight metadata.
/// </summary>
public class PreflightInterceptor : grpc_interceptors::Interceptor
{
    private readonly string _Authority;

    /// <summary>
    /// Construct a new instance of <see cref="PreflightInterceptor"/>
    /// </summary>
    /// <param name="authority">The authority string.</param>
    /// <exception cref="ArgumentException"><paramref name="authority"/> cannot be null or whitespace.</exception>
    public PreflightInterceptor(string authority)
    {
        _Authority = authority ?? throw new ArgumentException("Cannot be null or whitespace", nameof(authority));
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncUnaryCall{TRequest, TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncUnaryCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncUnaryCall<TResponse> AsyncUnaryCall<TRequest, TResponse>(
        TRequest request,
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncUnaryCallContinuation<TRequest, TResponse> continuation
    )
    {
        SetPreflightMetadata(ref context);

        return continuation(request, context);
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.BlockingUnaryCall{TRequest, TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, BlockingUnaryCallContinuation{TRequest, TResponse})"/>
    public override TResponse BlockingUnaryCall<TRequest, TResponse>(
        TRequest request,
        grpc_interceptors.ClientInterceptorContext<TRequest, TResponse> context,
        BlockingUnaryCallContinuation<TRequest, TResponse> continuation
    )
    {
        SetPreflightMetadata(ref context);

        return continuation(request, context);
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncClientStreamingCall{TRequest, TResponse}(grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncClientStreamingCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncClientStreamingCall<TRequest, TResponse> AsyncClientStreamingCall<TRequest, TResponse>(
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncClientStreamingCallContinuation<TRequest, TResponse> continuation
    )
    {
        SetPreflightMetadata(ref context);

        return continuation(context);
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncServerStreamingCall{TRequest, TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncServerStreamingCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncServerStreamingCall<TResponse> AsyncServerStreamingCall<TRequest, TResponse>(
        TRequest request,
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncServerStreamingCallContinuation<TRequest, TResponse> continuation
    )
    {
        SetPreflightMetadata(ref context);

        return continuation(request, context);
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncDuplexStreamingCall{TRequest, TResponse}(grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncDuplexStreamingCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncDuplexStreamingCall<TRequest, TResponse> AsyncDuplexStreamingCall<TRequest, TResponse>(
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncDuplexStreamingCallContinuation<TRequest, TResponse> continuation
    )
    {
        SetPreflightMetadata(ref context);

        return continuation(context);
    }

    private void SetPreflightMetadata<TRequest, TResponse>(ref grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context)
        where TRequest : class
        where TResponse : class
    {
        var metadata = context.Options.Headers;
        if (metadata == null)
        {
            metadata = new grpc::Metadata();
            var options = context.Options.WithHeaders(metadata);
            context = new grpc_interceptors::ClientInterceptorContext<TRequest, TResponse>(context.Method, context.Host, options);
        }

        metadata.Add("authority", _Authority);
    }
}
