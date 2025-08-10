using grpc = Grpc.Core;
using grpc_interceptors = Grpc.Core.Interceptors;

namespace Roblox.Grpc.Common.Interceptors;

using System;
using System.Threading.Tasks;

using Polly;
using Polly.CircuitBreaker;

/// <summary>
/// Implementation of <see cref="grpc_interceptors::Interceptor"/> to handle preflight metadata.
/// </summary>
public class CircuitBreakerPolicyInterceptor : grpc_interceptors::Interceptor
{
    private readonly AsyncCircuitBreakerPolicy _CircuitBreakerPolicy;

    /// <summary>
    /// Construct a new instance of <see cref="CircuitBreakerPolicyInterceptor"/>
    /// </summary>
    /// <param name="minimumThroughput">The minimum throughput for clients.</param>
    /// <param name="failureThreshold">The failure threshold for clients.</param>
    /// <param name="samplingDuration">The sampling duration for clients.</param>
    /// <param name="durationOfBreak">The duration of break for clients.</param>
    public CircuitBreakerPolicyInterceptor(int minimumThroughput, double failureThreshold, TimeSpan samplingDuration, TimeSpan durationOfBreak)
    {
        _CircuitBreakerPolicy = Policy.Handle<grpc::RpcException>().AdvancedCircuitBreakerAsync(failureThreshold, samplingDuration, minimumThroughput, durationOfBreak);
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncUnaryCall{TRequest, TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncUnaryCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncUnaryCall<TResponse> AsyncUnaryCall<TRequest, TResponse>(
        TRequest request,
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncUnaryCallContinuation<TRequest, TResponse> continuation
    )
    {
        return _CircuitBreakerPolicy.ExecuteAsync(() => Task.FromResult(continuation(request, context))).Result;
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.BlockingUnaryCall{TRequest, TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, BlockingUnaryCallContinuation{TRequest, TResponse})"/>
    public override TResponse BlockingUnaryCall<TRequest, TResponse>(
        TRequest request,
        grpc_interceptors.ClientInterceptorContext<TRequest, TResponse> context,
        BlockingUnaryCallContinuation<TRequest, TResponse> continuation
    )
    {
        return _CircuitBreakerPolicy.ExecuteAsync(() => Task.FromResult(continuation(request, context))).Result;
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncClientStreamingCall{TRequest, TResponse}(grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncClientStreamingCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncClientStreamingCall<TRequest, TResponse> AsyncClientStreamingCall<TRequest, TResponse>(
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncClientStreamingCallContinuation<TRequest, TResponse> continuation
    )
    {
        return _CircuitBreakerPolicy.ExecuteAsync(() => Task.FromResult(continuation(context))).Result;
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncServerStreamingCall{TRequest, TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncServerStreamingCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncServerStreamingCall<TResponse> AsyncServerStreamingCall<TRequest, TResponse>(
        TRequest request,
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncServerStreamingCallContinuation<TRequest, TResponse> continuation
    )
    {
        return _CircuitBreakerPolicy.ExecuteAsync(() => Task.FromResult(continuation(request, context))).Result;
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncDuplexStreamingCall{TRequest, TResponse}(grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncDuplexStreamingCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncDuplexStreamingCall<TRequest, TResponse> AsyncDuplexStreamingCall<TRequest, TResponse>(
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncDuplexStreamingCallContinuation<TRequest, TResponse> continuation
    )
    {
        return _CircuitBreakerPolicy.ExecuteAsync(() => Task.FromResult(continuation(context))).Result;
    }
}
