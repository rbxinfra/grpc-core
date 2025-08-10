namespace Roblox.GrpcPrometheus.Models;

using Prometheus;

using grpc_prometheus = Helpers;

/// <summary>
/// Metrics for the <see cref="ServerInterceptor"/>
/// </summary>
public sealed class ServerMetrics : grpc_prometheus::MetricsBase
{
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
    /// Construct a new instance of <see cref="ServerMetrics"/>
    /// </summary>
    /// <param name="latencyHistogramBuckets">The latency histogream buckets.</param>
    public ServerMetrics(double[] latencyHistogramBuckets = null)
	{
		latencyHistogramBuckets ??= _DefaultLatencyBuckets;

		RequestCounter = Metrics.CreateCounter(
			"grpc_server_started_total",
			"Total number of RPCs started on the server", 
			"grpc_type",
			"grpc_service",
			"grpc_method"
		);

		ResponseCounter = Metrics.CreateCounter(
			"grpc_server_handled_total",
			"Total number of RPCs completed on the server, regardless of success or failure", 
			"grpc_type",
			"grpc_service",
			"grpc_method",
			"grpc_code"
		);

		StreamReceivedCounter = Metrics.CreateCounter(
			"grpc_server_msg_received_total",
			"Total number of RPC stream messages received on the server", 
			"grpc_type",
			"grpc_service",
			"grpc_method"
		);

		StreamSentCounter = Metrics.CreateCounter(
			"grpc_server_msg_sent_total",
			"Total number of gRPC stream messages sent by the server", 
			"grpc_type",
			"grpc_service",
			"grpc_method"
		);

		LatencyHistogram = Metrics.CreateHistogram(
			"grpc_server_handling_seconds",
			"Histogram of response latency (seconds) of gRPC",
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
}
