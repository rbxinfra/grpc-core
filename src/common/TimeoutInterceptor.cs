using grpc = Grpc.Core;
using grpc_interceptors = Grpc.Core.Interceptors;

namespace Roblox.Grpc.Common.Interceptors;

using System;

/// <summary>
/// Implementation of <see cref="grpc_interceptors::Interceptor"/> to handle timeouts.
/// </summary>
public class TimeoutInterceptor : grpc_interceptors::Interceptor
{
    private readonly TimeSpan _Timeout;

    /// <summary>
    /// Construct a new instance of <see cref="TimeoutInterceptor"/>
    /// </summary>
    /// <param name="timeout">The timeout as a <see cref="TimeSpan"/></param>
    public TimeoutInterceptor(TimeSpan timeout)
    {
        _Timeout = timeout;
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncUnaryCall{TRequest, TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncUnaryCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncUnaryCall<TResponse> AsyncUnaryCall<TRequest, TResponse>(
        TRequest request,
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncUnaryCallContinuation<TRequest, TResponse> continuation
    )
    {
        SetDeadline(ref context);

        return continuation(request, context);
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.BlockingUnaryCall{TRequest, TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, BlockingUnaryCallContinuation{TRequest, TResponse})"/>
    public override TResponse BlockingUnaryCall<TRequest, TResponse>(
        TRequest request,
        grpc_interceptors.ClientInterceptorContext<TRequest, TResponse> context,
        BlockingUnaryCallContinuation<TRequest, TResponse> continuation
    )
    {
        SetDeadline(ref context);

        return continuation(request, context);
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncClientStreamingCall{TRequest, TResponse}(grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncClientStreamingCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncClientStreamingCall<TRequest, TResponse> AsyncClientStreamingCall<TRequest, TResponse>(
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncClientStreamingCallContinuation<TRequest, TResponse> continuation
    )
    {
        SetDeadline(ref context);

        return continuation(context);
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncServerStreamingCall{TRequest, TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncServerStreamingCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncServerStreamingCall<TResponse> AsyncServerStreamingCall<TRequest, TResponse>(
        TRequest request,
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncServerStreamingCallContinuation<TRequest, TResponse> continuation
    )
    {
        SetDeadline(ref context);

        return continuation(request, context);
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncDuplexStreamingCall{TRequest, TResponse}(grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncDuplexStreamingCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncDuplexStreamingCall<TRequest, TResponse> AsyncDuplexStreamingCall<TRequest, TResponse>(
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncDuplexStreamingCallContinuation<TRequest, TResponse> continuation
    )
    {
        SetDeadline(ref context);

        return continuation(context);
    }

    

    private void SetDeadline<TRequest, TResponse>(ref grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context)
        where TRequest : class
        where TResponse : class
    {
        context.Options.WithDeadline(DateTime.Now.Add(_Timeout));
    }
}
