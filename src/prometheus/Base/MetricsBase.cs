using grpc = Grpc.Core;

namespace Roblox.GrpcPrometheus.Helpers;

using Prometheus;

using grpc_metrics = Roblox.Grpc.Common.Metrics;

/// <summary>
/// Base class for metrics.
/// </summary>
public abstract class MetricsBase
{
    /// <summary>
    /// Default latency buckets
    /// </summary>
    protected static readonly double[] _DefaultLatencyBuckets = new[] { 0.001, 0.005, 0.01, 0.05, 0.075, 0.1, 0.25, 0.5, 1, 2, 5, 10 };

    /// <summary>
    /// Should enable latency metrics?
    /// </summary>
    public abstract bool EnableLatencyMetrics { get; set; }

    /// <summary>
    /// Gets the <see cref="Counter"/> for requests.
    /// </summary>
    public abstract Counter RequestCounter { get; }

    /// <summary>
    /// Gets the <see cref="Counter"/> for responses.
    /// </summary>
    public abstract Counter ResponseCounter { get; }

    /// <summary>
    /// Gets the <see cref="Counter"/> for streams recieved.
    /// </summary>
    public abstract Counter StreamReceivedCounter { get; }

    /// <summary>
    /// Gets the <see cref="Counter"/> for streams sent.
    /// </summary>
    public abstract Counter StreamSentCounter { get; }

    /// <summary>
    /// Gets the <see cref="Histogram"/> for latency.
    /// </summary>
    public abstract Histogram LatencyHistogram { get; }

    /// <summary>
    /// Increment the <see cref="RequestCounter"/>
    /// </summary>
    /// <param name="method">The <see cref="grpc_metrics::GrpcMethodInfo"/></param>
    /// <param name="inc">The amount to increment by.</param>
    public virtual void RequestCounterInc(grpc_metrics::GrpcMethodInfo method, double inc = 1)
        => RequestCounter.Labels(method.MethodType, method.ServiceName, method.Name).Inc(inc);

    /// <summary>
    /// Increment the <see cref="ResponseCounter"/>
    /// </summary>
    /// <param name="method">The <see cref="grpc_metrics::GrpcMethodInfo"/></param>
    /// <param name="code">The <see cref="grpc::StatusCode"/></param>
    /// <param name="inc">The amount to increment by.</param>
    public virtual void ResponseCounterInc(grpc_metrics::GrpcMethodInfo method, grpc::StatusCode code, double inc = 1)
        => ResponseCounter.Labels(method.MethodType, method.ServiceName, method.Name, code.ToString()).Inc(inc);

    /// <summary>
    /// Increment the <see cref="StreamReceivedCounter"/>
    /// </summary>
    /// <param name="method">The <see cref="grpc_metrics::GrpcMethodInfo"/></param>
    /// <param name="inc">The amount to increment by.</param>
    public virtual void StreamReceivedCounterInc(grpc_metrics::GrpcMethodInfo method, double inc = 1)
        => StreamReceivedCounter.Labels(method.MethodType, method.ServiceName, method.Name).Inc(inc);

    /// <summary>
    /// Increment the <see cref="StreamSentCounter"/>
    /// </summary>
    /// <param name="method">The <see cref="grpc_metrics::GrpcMethodInfo"/></param>
    /// <param name="inc">The amount to increment by.</param>
    public virtual void StreamSentCounterInc(grpc_metrics::GrpcMethodInfo method, double inc = 1)
        => StreamSentCounter.Labels(method.MethodType, method.ServiceName, method.Name).Inc(inc);

    /// <summary>
    /// Record the <see cref="LatencyHistogram"/>
    /// </summary>
    /// <param name="method">The <see cref="grpc_metrics::GrpcMethodInfo"/></param>
    /// <param name="value">The value.</param>
    public virtual void RecordLatency(grpc_metrics::GrpcMethodInfo method, double value)
    {
        if (EnableLatencyMetrics)
            LatencyHistogram.Labels(method.MethodType, method.ServiceName, method.Name).Observe(value);
    }
}
