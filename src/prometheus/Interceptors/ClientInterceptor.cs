using grpc = Grpc.Core;
using grpc_interceptors = Grpc.Core.Interceptors;

namespace Roblox.GrpcPrometheus;

using System.Diagnostics;

using grpc_models = Models;
using grpc_prometheus = Helpers;
using grpc_metrics = Roblox.Grpc.Common.Metrics;

/// <summary>
/// Client interceptor for the <see cref="grpc_models::ClientMetrics"/>
/// </summary>
public class ClientInterceptor : grpc_interceptors::Interceptor
{
    private readonly grpc_prometheus::MetricsBase _metrics;

    /// <summary>
    /// Should latency metrics be enabled?
    /// </summary>
    public bool EnableLatencyMetrics
    {
        get => _metrics.EnableLatencyMetrics;
        set => _metrics.EnableLatencyMetrics = value;
    }

    /// <summary>
    /// Construct a new instance of <see cref="ClientInterceptor"/>
    /// </summary>
    /// <param name="enableLatencyMetrics">Should latency metrics be enabled?</param>
    /// <param name="latencyHistogramBuckets">The latency histogream buckets.</param>
    public ClientInterceptor(bool enableLatencyMetrics = false, double[] latencyHistogramBuckets = null)
    {
        _metrics = new grpc_models::ClientMetrics(latencyHistogramBuckets);

        EnableLatencyMetrics = enableLatencyMetrics;
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.BlockingUnaryCall{TRequest, TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, BlockingUnaryCallContinuation{TRequest, TResponse})"/>
    public override TResponse BlockingUnaryCall<TRequest, TResponse>(
        TRequest request, 
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        BlockingUnaryCallContinuation<TRequest, TResponse> continuation
    )
    {
        var method = new grpc_metrics::GrpcMethodInfo(context.Method.FullName, context.Method.Type);
        _metrics.RequestCounterInc(method);

        var sw = Stopwatch.StartNew();

        TResponse result;
        try
        {
            result = continuation(request, context);

            _metrics.ResponseCounterInc(method, grpc::StatusCode.OK);
            _metrics.RecordLatency(method, sw.Elapsed.TotalSeconds);
        }
        catch (grpc::RpcException ex)
        {
            _metrics.ResponseCounterInc(method, ex.Status.StatusCode);

            throw;
        }

        return result;
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncUnaryCall{TRequest, TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncUnaryCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncUnaryCall<TResponse> AsyncUnaryCall<TRequest, TResponse>(
        TRequest request,
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
        AsyncUnaryCallContinuation<TRequest, TResponse> continuation
    )
    {
        var method = new grpc_metrics::GrpcMethodInfo(context.Method.FullName, context.Method.Type);
        _metrics.RequestCounterInc(method);

        var sw = Stopwatch.StartNew();

        var call = continuation(request, context);

        call.ResponseAsync.ContinueWith(
            t =>
            {
                if (t.Exception == null)
                {
                    _metrics.ResponseCounterInc(method, grpc::StatusCode.OK);
                    _metrics.RecordLatency(method, sw.Elapsed.TotalSeconds);

                    return;
                }

                var ex = (grpc::RpcException)t.Exception.InnerException;
                _metrics.ResponseCounterInc(method, ex.Status.StatusCode);
            }
        );

        return call;
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncClientStreamingCall{TRequest, TResponse}(grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncClientStreamingCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncClientStreamingCall<TRequest, TResponse> AsyncClientStreamingCall<TRequest, TResponse>(
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context, 
        AsyncClientStreamingCallContinuation<TRequest, TResponse> continuation
    )
    {
        var method = new grpc_metrics::GrpcMethodInfo(context.Method.FullName, context.Method.Type);
        _metrics.RequestCounterInc(method);

        var sw = Stopwatch.StartNew();

        var continuationCall = continuation(context);
        var call = new grpc::AsyncClientStreamingCall<TRequest, TResponse>(
            new grpc_metrics::WrapperClientStreamWriter<TRequest>(continuationCall.RequestStream, () => _metrics.StreamSentCounterInc(method)),
            continuationCall.ResponseAsync,
            continuationCall.ResponseHeadersAsync,
            continuationCall.GetStatus,
            continuationCall.GetTrailers,
            continuationCall.Dispose
        );

        call.ResponseAsync.ContinueWith(
            t =>
            {
                if (t.Exception == null)
                {
                    _metrics.ResponseCounterInc(method, grpc::StatusCode.OK);
                    _metrics.RecordLatency(method, sw.Elapsed.TotalSeconds);

                    return;
                }

                var ex = (grpc::RpcException)t.Exception.InnerException;
                _metrics.ResponseCounterInc(method, ex.Status.StatusCode);
            }
        );

        return call;
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncServerStreamingCall{TRequest, TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncServerStreamingCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncServerStreamingCall<TResponse> AsyncServerStreamingCall<TRequest, TResponse>(
        TRequest request,
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context, 
        AsyncServerStreamingCallContinuation<TRequest, TResponse> continuation
    )
    {
        var method = new grpc_metrics::GrpcMethodInfo(context.Method.FullName, context.Method.Type);
        _metrics.RequestCounterInc(method);

        var sw = Stopwatch.StartNew();

        grpc::AsyncServerStreamingCall<TResponse> call;
        try
        {
            var continuationCall = continuation(request, context);
            call = new grpc::AsyncServerStreamingCall<TResponse>(
                new grpc_metrics::WrapperStreamReader<TResponse>(continuationCall.ResponseStream, () => _metrics.StreamReceivedCounterInc(method)),
                continuationCall.ResponseHeadersAsync,
                continuationCall.GetStatus,
                continuationCall.GetTrailers,
                continuationCall.Dispose
            );

            _metrics.ResponseCounterInc(method, grpc::StatusCode.OK);
            _metrics.RecordLatency(method, sw.Elapsed.TotalSeconds);
        }
        catch (grpc::RpcException ex)
        {
            _metrics.ResponseCounterInc(method, ex.Status.StatusCode);

            throw;
        }

        return call;
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncDuplexStreamingCall{TRequest, TResponse}(grpc_interceptors.ClientInterceptorContext{TRequest, TResponse}, AsyncDuplexStreamingCallContinuation{TRequest, TResponse})"/>
    public override grpc::AsyncDuplexStreamingCall<TRequest, TResponse> AsyncDuplexStreamingCall<TRequest, TResponse>(
        grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context, 
        AsyncDuplexStreamingCallContinuation<TRequest, TResponse> continuation
    )
    {
        var method = new grpc_metrics::GrpcMethodInfo(context.Method.FullName, context.Method.Type);
        _metrics.RequestCounterInc(method);

        var sw = Stopwatch.StartNew();

        grpc::AsyncDuplexStreamingCall<TRequest, TResponse> call;
        try
        {
            var continuationCall = continuation(context);
            var responseStream = new grpc_metrics::WrapperStreamReader<TResponse>(
                continuationCall.ResponseStream, 
                () => _metrics.StreamReceivedCounterInc(method)
            );
            call = new grpc::AsyncDuplexStreamingCall<TRequest, TResponse>(
                new grpc_metrics::WrapperClientStreamWriter<TRequest>(continuationCall.RequestStream, () => _metrics.StreamSentCounterInc(method)),
                responseStream,
                continuationCall.ResponseHeadersAsync,
                continuationCall.GetStatus,
                continuationCall.GetTrailers,
                continuationCall.Dispose
            );

            _metrics.ResponseCounterInc(method, grpc::StatusCode.OK);
            _metrics.RecordLatency(method, sw.Elapsed.TotalSeconds);
        }
        catch (grpc::RpcException ex)
        {
            _metrics.ResponseCounterInc(method, ex.Status.StatusCode);

            throw;
        }

        return call;
    }
}
