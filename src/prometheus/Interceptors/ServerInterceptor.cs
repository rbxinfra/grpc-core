using grpc = Grpc.Core;
using grpc_interceptors = Grpc.Core.Interceptors;

namespace Roblox.GrpcPrometheus;

using System;
using System.Diagnostics;
using System.Threading.Tasks;

using Prometheus;

using grpc_models = Models;
using grpc_prometheus = Helpers;
using grpc_metrics = Roblox.Grpc.Common.Metrics;

/// <summary>
/// Server interceptor for the <see cref="grpc_models::ServerMetrics"/>
/// </summary>
public class ServerInterceptor : grpc_interceptors::Interceptor
{
    /// <summary>
    /// Configuration for the <see cref="ServerInterceptor"/>
    /// </summary>
    public class Configuration
    {
        internal readonly grpc_prometheus::MetricsBase _metrics;

        /// <summary>
        /// Should latency metrics be enabled?
        /// </summary>
        public bool EnableLatencyMetrics
        {
            get => _metrics.EnableLatencyMetrics;
            set => _metrics.EnableLatencyMetrics = value;
        }

        /// <summary>
        /// Construct a new instance of <see cref="Configuration"/>
        /// </summary>
        /// <param name="defaultMetrics">Should collect default metrics?</param>
        /// <param name="enableLatencyMetrics">Should latency metrics be enabled?</param>
        /// <param name="latencyHistogramBuckets">The latency histogream buckets.</param>
        public Configuration(bool defaultMetrics = true, bool enableLatencyMetrics = true, double[] latencyHistogramBuckets = null)
        {
            if (!defaultMetrics) Metrics.SuppressDefaultMetrics();

            _metrics = new grpc_models::ServerMetrics(latencyHistogramBuckets);

            EnableLatencyMetrics = enableLatencyMetrics;
        }

    }

    private const string _RequestHandlingStopwatch = "stopwatch";
    private readonly Configuration _config;
    private readonly grpc_prometheus::MetricsBase _metrics;

    /// <summary>
    /// Should latency metrics be enabled?
    /// </summary>
    public bool EnableLatencyMetrics
    {
        get => _config.EnableLatencyMetrics;
        set => _config.EnableLatencyMetrics = value;
    }

    /// <summary>
    /// Construct a new instance of <see cref="ServerInterceptor"/>
    /// </summary>
    /// <param name="config">The <see cref="Configuration"/></param>
    public ServerInterceptor(Configuration config = null)
    {
        config ??= new Configuration();

        _config = config;
        _metrics = config._metrics;
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.UnaryServerHandler{TRequest, TResponse}(TRequest, grpc.ServerCallContext, grpc.UnaryServerMethod{TRequest, TResponse})"/>
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request, 
        grpc::ServerCallContext context,
        grpc::UnaryServerMethod<TRequest, TResponse> continuation
    )
    {
        var method = new grpc_metrics::GrpcMethodInfo(context.Method, grpc::MethodType.Unary);
        _metrics.RequestCounterInc(method);

        var sw = Stopwatch.StartNew();
        context.UserState.Add(_RequestHandlingStopwatch, sw);

        try
        {
            var result = await continuation(request, context).ConfigureAwait(false);

            _metrics.ResponseCounterInc(method, context.Status.StatusCode);
            _metrics.RecordLatency(method, sw.Elapsed.TotalSeconds);

            return result;
        }
        catch (grpc::RpcException ex)
        {
            _metrics.ResponseCounterInc(method, ex.Status.StatusCode);

            throw;
        }
        catch (Exception)
        {
            _metrics.ResponseCounterInc(method, grpc::StatusCode.Unknown);

            throw;
        }
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.ServerStreamingServerHandler{TRequest, TResponse}(TRequest, grpc.IServerStreamWriter{TResponse}, grpc.ServerCallContext, grpc.ServerStreamingServerMethod{TRequest, TResponse})"/>
    public override async Task ServerStreamingServerHandler<TRequest, TResponse>(
        TRequest request,
        grpc::IServerStreamWriter<TResponse> responseStream,
        grpc::ServerCallContext context,
        grpc::ServerStreamingServerMethod<TRequest, TResponse> continuation
    )
    {
        var method = new grpc_metrics::GrpcMethodInfo(context.Method, grpc::MethodType.ServerStreaming);
        _metrics.RequestCounterInc(method);

        var sw = Stopwatch.StartNew();
        context.UserState.Add(_RequestHandlingStopwatch, sw);

        try
        {
            await continuation(
                request,
                new grpc_metrics::WrapperServerStreamWriter<TResponse>(responseStream, () => _metrics.StreamSentCounterInc(method)),
                context
            ).ConfigureAwait(false);

            _metrics.ResponseCounterInc(method, grpc::StatusCode.OK);
            _metrics.RecordLatency(method, sw.Elapsed.TotalSeconds);
        }
        catch (grpc::RpcException ex)
        {
            _metrics.ResponseCounterInc(method, ex.Status.StatusCode);

            throw;
        }
        catch (Exception)
        {
            _metrics.ResponseCounterInc(method, grpc::StatusCode.Unknown);

            throw;
        }
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.ClientStreamingServerHandler{TRequest, TResponse}(grpc.IAsyncStreamReader{TRequest}, grpc.ServerCallContext, grpc.ClientStreamingServerMethod{TRequest, TResponse})"/>
    public override async Task<TResponse> ClientStreamingServerHandler<TRequest, TResponse>(
        grpc::IAsyncStreamReader<TRequest> requestStream,
        grpc::ServerCallContext context,
        grpc::ClientStreamingServerMethod<TRequest, TResponse> continuation
    )
    {
        var method = new grpc_metrics::GrpcMethodInfo(context.Method, grpc::MethodType.ClientStreaming);
        _metrics.RequestCounterInc(method);

        var sw = Stopwatch.StartNew();
        context.UserState.Add(_RequestHandlingStopwatch, sw);

        try
        {
            var result = await continuation(
                new grpc_metrics::WrapperStreamReader<TRequest>(requestStream, () => _metrics.StreamReceivedCounterInc(method)),
                context
            ).ConfigureAwait(false);

            _metrics.ResponseCounterInc(method, grpc::StatusCode.OK);
            _metrics.RecordLatency(method, sw.Elapsed.TotalSeconds);

            return result;
        }
        catch (grpc::RpcException ex)
        {
            _metrics.ResponseCounterInc(method, ex.Status.StatusCode);

            throw;
        }
        catch (Exception)
        {
            _metrics.ResponseCounterInc(method, grpc::StatusCode.Unknown);

            throw;
        }
    }

    /// <inheritdoc cref="grpc_interceptors::Interceptor.DuplexStreamingServerHandler{TRequest, TResponse}(grpc.IAsyncStreamReader{TRequest}, grpc.IServerStreamWriter{TResponse}, grpc.ServerCallContext, grpc.DuplexStreamingServerMethod{TRequest, TResponse})"/>
    public override async Task DuplexStreamingServerHandler<TRequest, TResponse>(
        grpc::IAsyncStreamReader<TRequest> requestStream, 
        grpc::IServerStreamWriter<TResponse> responseStream,
        grpc::ServerCallContext context, 
        grpc::DuplexStreamingServerMethod<TRequest, TResponse> continuation
    )
    {
        var method = new grpc_metrics::GrpcMethodInfo(context.Method, grpc::MethodType.DuplexStreaming);
        _metrics.RequestCounterInc(method);

        var sw = Stopwatch.StartNew();
        context.UserState.Add(_RequestHandlingStopwatch, sw);

        try
        {
            await continuation(
                new grpc_metrics::WrapperStreamReader<TRequest>(requestStream, () => _metrics.StreamReceivedCounterInc(method)),
                new grpc_metrics::WrapperServerStreamWriter<TResponse>(responseStream, () => _metrics.StreamSentCounterInc(method)),
                context
            ).ConfigureAwait(false);

            _metrics.ResponseCounterInc(method, grpc::StatusCode.OK);
            _metrics.RecordLatency(method, sw.Elapsed.TotalSeconds);
        }
        catch (grpc::RpcException ex)
        {
            _metrics.ResponseCounterInc(method, ex.Status.StatusCode);

            throw;
        }
        catch (Exception)
        {
            _metrics.ResponseCounterInc(method, grpc::StatusCode.Unknown);

            throw;
        }
    }
}
