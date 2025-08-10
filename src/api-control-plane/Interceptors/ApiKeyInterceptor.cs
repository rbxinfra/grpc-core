using grpc = Grpc.Core;
using grpc_interceptors = Grpc.Core.Interceptors;

namespace Roblox.Grpc.Client.ApiControlPlane;

using System;

/// <summary>
/// <see cref="grpc_interceptors::Interceptor"/> used to add API Key metadata to calls.
/// </summary>
public class ApiKeyInterceptor : grpc_interceptors::Interceptor
{
    private const string _ApiKeyMetadata = "Roblox-Api-Key";
    
    private readonly string _ApiKey;

    /// <summary>
    /// Construct a new instance of <see cref="ApiKeyInterceptor"/>
    /// </summary>
    /// <param name="apiKey">The API Key</param>
    /// <exception cref="ArgumentException"><paramref name="apiKey"/> cannot be null or whitespace</exception>
    public ApiKeyInterceptor(string apiKey)
    {
        _ApiKey = apiKey ?? throw new ArgumentException("Cannot be null or whitespace", nameof(apiKey));
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncUnaryCall{TRequest, TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncUnaryCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncUnaryCall<TResponse> AsyncUnaryCall<TRequest, TResponse>(
        TRequest request,
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncUnaryCallContinuation<TRequest, TResponse> continuation
    )
    {
        AddApiKeyMetadata(ref context);

        return continuation(request, context);
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.BlockingUnaryCall{TRequest, TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, BlockingUnaryCallContinuation{TRequest, TResponse})"/>
    public override TResponse BlockingUnaryCall<TRequest, TResponse>(
        TRequest request,
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        BlockingUnaryCallContinuation<TRequest, TResponse> continuation
    )
    {
        AddApiKeyMetadata(ref context);

        return continuation(request, context);
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncClientStreamingCall{TRequest, TResponse}(grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncClientStreamingCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncClientStreamingCall<TRequest, TResponse> AsyncClientStreamingCall<TRequest, TResponse>(
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncClientStreamingCallContinuation<TRequest, TResponse> continuation
    )
    {
        AddApiKeyMetadata(ref context);

        return continuation(context);
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncServerStreamingCall{TRequest, TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncServerStreamingCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncServerStreamingCall<TResponse> AsyncServerStreamingCall<TRequest, TResponse>(
        TRequest request,
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncServerStreamingCallContinuation<TRequest, TResponse> continuation
    )
    {
        AddApiKeyMetadata(ref context);

        return continuation(request, context);
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncDuplexStreamingCall{TRequest, TResponse}(grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncDuplexStreamingCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncDuplexStreamingCall<TRequest, TResponse> AsyncDuplexStreamingCall<TRequest, TResponse>(
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncDuplexStreamingCallContinuation<TRequest, TResponse> continuation
    )
    {
        AddApiKeyMetadata(ref context);

        return continuation(context);
    }

    private void AddApiKeyMetadata<TRequest, TResponse>(ref grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context)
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

        metadata.Add(_ApiKeyMetadata, _ApiKey);
    }
}
