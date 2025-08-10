using grpc = Grpc.Core;
using grpc_interceptors = Grpc.Core.Interceptors;

namespace Roblox.Grpc.ClientDefaults.Interceptors;

using System;

using RequestContext;

/// <summary>
/// Interceptor implementation for Roblox Request Context.
/// </summary>
public class RequestContextInterceptor : grpc_interceptors::Interceptor
{
    private readonly IRequestContextLoader _RequestContextLoader;

    /// <summary>
    /// Construct a new instance of <see cref="RequestContextInterceptor"/>
    /// </summary>
    /// <param name="requestContextLoader">The <see cref="IRequestContextLoader"/></param>
    /// <exception cref="ArgumentNullException"><paramref name="requestContextLoader"/> cannot be null.</exception>
    public RequestContextInterceptor(IRequestContextLoader requestContextLoader)
    {
        _RequestContextLoader = requestContextLoader ?? throw new ArgumentNullException(nameof(requestContextLoader));
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncUnaryCall{TRequest, TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncUnaryCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncUnaryCall<TResponse> AsyncUnaryCall<TRequest, TResponse>(
        TRequest request,
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncUnaryCallContinuation<TRequest, TResponse> continuation
    )
    {
        AddRequestContextMetadata(ref context);

        return continuation(request, context);
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.BlockingUnaryCall{TRequest, TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, BlockingUnaryCallContinuation{TRequest, TResponse})"/>
    public override TResponse BlockingUnaryCall<TRequest, TResponse>(
        TRequest request,
        grpc_interceptors.ClientInterceptorContext<TRequest, TResponse> context,
        BlockingUnaryCallContinuation<TRequest, TResponse> continuation
    )
    {
        AddRequestContextMetadata(ref context);

        return continuation(request, context);
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncClientStreamingCall{TRequest, TResponse}(grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncClientStreamingCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncClientStreamingCall<TRequest, TResponse> AsyncClientStreamingCall<TRequest, TResponse>(
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncClientStreamingCallContinuation<TRequest, TResponse> continuation
    )
    {
        AddRequestContextMetadata(ref context);

        return continuation(context);
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncServerStreamingCall{TRequest, TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncServerStreamingCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncServerStreamingCall<TResponse> AsyncServerStreamingCall<TRequest, TResponse>(
        TRequest request,
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncServerStreamingCallContinuation<TRequest, TResponse> continuation
    )
    {
        AddRequestContextMetadata(ref context);

        return continuation(request, context);
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncDuplexStreamingCall{TRequest, TResponse}(grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncDuplexStreamingCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncDuplexStreamingCall<TRequest, TResponse> AsyncDuplexStreamingCall<TRequest, TResponse>(
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncDuplexStreamingCallContinuation<TRequest, TResponse> continuation
    )
    {
        AddRequestContextMetadata(ref context);

        return continuation(context);
    }

    private void AddRequestContextMetadata<TRequest, TResponse>(ref grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context)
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

        foreach (var contextItem in _RequestContextLoader.GetCurrentContext().ToKeyValuePairs())
            metadata.Add(contextItem.Key, contextItem.Value ?? string.Empty);
    }
}
