using grpc = Grpc.Core;

namespace Roblox.GrpcPrometheus.Models;

using System;
using Prometheus;

using grpc_prometheus = Helpers;
using grpc_metrics = Roblox.Grpc.Common.Metrics;

/// <summary>
/// Metrics for the <see cref="ClientInterceptor"/>
/// </summary>
public sealed class ClientMetrics : grpc_prometheus::MetricsBase
{
    private readonly string _CallerName;

    /// <inheritdoc cref="grpc_prometheus::MetricsBase.EnableLatencyMetrics"/>
    public override bool EnableLatencyMetrics { get; set; }

    /// <inheritdoc cref="grpc_prometheus::MetricsBase.RequestCounter"/>
    public override Counter RequestCounter { get; }

    /// <inheritdoc cref="grpc_prometheus::MetricsBase.ResponseCounter"/>
    public override Counter ResponseCounter { get; }

    /// <inheritdoc cref="grpc_prometheus::MetricsBase.StreamReceivedCounter"/>
    public override Counter StreamReceivedCounter { get; }

    /// <inheritdoc cref="grpc_prometheus::MetricsBase.StreamSentCounter"/>
    public override Counter StreamSentCounter { get; }

    /// <inheritdoc cref="grpc_prometheus::MetricsBase.LatencyHistogram"/>
    public override Histogram LatencyHistogram { get; }

    /// <summary>
    /// Construct a new instance of <see cref="ClientMetrics"/>
    /// </summary>
    /// <param name="latencyHistogramBuckets">The latency histogream buckets.</param>
    public ClientMetrics(double[] latencyHistogramBuckets = null)
    {
        latencyHistogramBuckets ??= _DefaultLatencyBuckets;

        _CallerName = null;

        RequestCounter = Metrics.CreateCounter(
            "grpc_client_started_total",
            "Total number of RPCs started on the client",
            "grpc_type",
            "grpc_service",
            "grpc_method"
        );

        ResponseCounter = Metrics.CreateCounter(
            "grpc_client_handled_total",
            "Total number of RPCs completed by the client, regardless of success or failure",
            "grpc_type",
            "grpc_service",
            "grpc_method",
            "grpc_code"
        );

        StreamReceivedCounter = Metrics.CreateCounter(
            "grpc_client_msg_received_total",
            "Total number of RPC stream messages received by the client",
            "grpc_type",
            "grpc_service",
            "grpc_method"
        );

        StreamSentCounter = Metrics.CreateCounter(
            "grpc_client_msg_sent_total",
            "Total number of gRPC stream messages sent by the client",
            "grpc_type",
            "grpc_service",
            "grpc_method"
        );

        LatencyHistogram = Metrics.CreateHistogram(
            "grpc_client_handling_seconds",
            "Histogram of response latency (seconds) of the gRPC",
            new HistogramConfiguration
            {
                Buckets = latencyHistogramBuckets,
                LabelNames = new[]
                {
                    "grpc_type",
                    "grpc_service",
                    "grpc_method"
                }
            }
        );

    }

    /// <summary>
    /// Construct a new instance of <see cref="ClientMetrics"/>
    /// </summary>
    /// <param name="callerName">The caller name.</param>
    /// <param name="latencyHistogramBuckets">The latency histogream buckets.</param>
    /// <exception cref="ArgumentException">You must specify the name of your service</exception>
    [Obsolete("Use constructor without callerName")]
    public ClientMetrics(string callerName, double[] latencyHistogramBuckets = null)
    {
        if (string.IsNullOrWhiteSpace(callerName))
            throw new ArgumentException("You must specify the name of your service", nameof(callerName));

        latencyHistogramBuckets ??= _DefaultLatencyBuckets;
        _CallerName = callerName;

        RequestCounter = Metrics.CreateCounter(
            "grpc_client_started_total",
            "Total number of RPCs started on the client",
            "grpc_type",
            "grpc_service",
            "grpc_method",
            "caller"
        );

        ResponseCounter = Metrics.CreateCounter(
            "grpc_client_handled_total",
            "Total number of RPCs completed by the client, regardless of success or failure",
            "grpc_type",
            "grpc_service",
            "grpc_method",
            "grpc_code",
            "caller"
        );

        StreamReceivedCounter = Metrics.CreateCounter(
            "grpc_client_msg_received_total",
            "Total number of RPC stream messages received by the client",
            "grpc_type",
            "grpc_service",
            "grpc_method",
            "caller"
        );

        StreamSentCounter = Metrics.CreateCounter(
            "grpc_client_msg_sent_total",
            "Total number of gRPC stream messages sent by the client",
            "grpc_type",
            "grpc_service",
            "grpc_method",
            "caller"
        );

        LatencyHistogram = Metrics.CreateHistogram(
            "grpc_client_handling_seconds",
            "Histogram of response latency (seconds) of the gRPC",
            new HistogramConfiguration
            {
                Buckets = latencyHistogramBuckets,
                LabelNames = new[]
                {
                    "grpc_type",
                    "grpc_service",
                    "grpc_method",
                    "caller"
                }
            }
        );
    }

    /// <inheritdoc cref="grpc_prometheus::MetricsBase.RequestCounterInc(grpc_metrics.GrpcMethodInfo, double)"/>
    public override void RequestCounterInc(grpc_metrics::GrpcMethodInfo method, double inc = 1)
    {
        if (_CallerName == null)
        {
            RequestCounter.Labels(method.MethodType, method.ServiceName, method.Name).Inc(inc);

            return;
        }

        RequestCounter.Labels(method.MethodType, method.ServiceName, method.Name, _CallerName).Inc(inc);
    }

    /// <inheritdoc cref="grpc_prometheus::MetricsBase.ResponseCounterInc(grpc_metrics.GrpcMethodInfo, grpc.StatusCode, double)"/>
    public override void ResponseCounterInc(grpc_metrics::GrpcMethodInfo method, grpc::StatusCode code, double inc = 1)
    {
        if (_CallerName == null)
        {
            ResponseCounter.Labels(method.MethodType, method.ServiceName, method.Name, code.ToString()).Inc(inc);

            return;
        }

        ResponseCounter.Labels(method.MethodType, method.ServiceName, method.Name, code.ToString(), _CallerName).Inc(inc);
    }

    /// <inheritdoc cref="grpc_prometheus::MetricsBase.StreamReceivedCounterInc(grpc_metrics.GrpcMethodInfo, double)"/>
    public override void StreamReceivedCounterInc(grpc_metrics::GrpcMethodInfo method, double inc = 1)
    {
        if (_CallerName == null)
        {
            StreamReceivedCounter.Labels(method.MethodType, method.ServiceName, method.Name).Inc(inc);

            return;
        }

        StreamReceivedCounter.Labels(method.MethodType, method.ServiceName, method.Name, _CallerName).Inc(inc);
    }

    /// <inheritdoc cref="grpc_prometheus::MetricsBase.StreamSentCounterInc(grpc_metrics.GrpcMethodInfo, double)"/>
    public override void StreamSentCounterInc(grpc_metrics::GrpcMethodInfo method, double inc = 1)
    {
        if (_CallerName == null)
        {
            StreamSentCounter.Labels(method.MethodType, method.ServiceName, method.Name).Inc(inc);

            return;
        }

        StreamSentCounter.Labels(method.MethodType, method.ServiceName, method.Name, _CallerName).Inc(inc);
    }

    /// <inheritdoc cref="grpc_prometheus::MetricsBase.RecordLatency(grpc_metrics.GrpcMethodInfo, double)"/>
    public override void RecordLatency(grpc_metrics::GrpcMethodInfo method, double value)
    {
        if (EnableLatencyMetrics)
        {
            if (_CallerName == null)
            {
                LatencyHistogram.Labels(method.MethodType, method.ServiceName, method.Name).Observe(value);

                return;
            }

            LatencyHistogram.Labels(method.MethodType, method.ServiceName, method.Name, _CallerName).Observe(value);
        }
    }
}
