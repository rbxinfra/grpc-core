namespace Roblox.Grpc.ClientDefaults;

using System;

using Instrumentation;

internal class GrpcClientPerformanceMonitor
{
    private const string _MetricsCategory = "Roblox.GrpcClient";

    /// <summary>
    /// Gets the <see cref="IRateOfCountsPerSecondCounter"/> for requests.
    /// </summary>
    public IRateOfCountsPerSecondCounter RequestCounter { get; }

    /// <summary>
    /// Gets the <see cref="IRateOfCountsPerSecondCounter"/> for responses.
    /// </summary>
    public IRateOfCountsPerSecondCounter ResponseCounter { get; }

    /// <summary>
    /// Gets the <see cref="IRateOfCountsPerSecondCounter"/> for streams recieved.
    /// </summary>
    public IRateOfCountsPerSecondCounter StreamReceivedCounter { get; }

    /// <summary>
    /// Gets the <see cref="IRateOfCountsPerSecondCounter"/> for streams sent.
    /// </summary>
    public IRateOfCountsPerSecondCounter StreamSentCounter { get; }

    /// <summary>
    /// Gets the <see cref="IAverageValueCounter"/> for latency.
    /// </summary>
    public IAverageValueCounter AverageTime { get; }

    public GrpcClientPerformanceMonitor(ICounterRegistry counterRegistry, string instanceName)
    {
        if (counterRegistry == null) throw new ArgumentNullException(nameof(counterRegistry));
        if (string.IsNullOrEmpty(instanceName)) throw new ArgumentException("Value cannot be null or empty", instanceName);

        RequestCounter = counterRegistry.GetRateOfCountsPerSecondCounter(_MetricsCategory, "Requests/s", instanceName);
        ResponseCounter = counterRegistry.GetRateOfCountsPerSecondCounter(_MetricsCategory, "Responses/s", instanceName);
        StreamReceivedCounter = counterRegistry.GetRateOfCountsPerSecondCounter(_MetricsCategory, "Messages Rcv/s", instanceName);
        StreamSentCounter = counterRegistry.GetRateOfCountsPerSecondCounter(_MetricsCategory, "Messages Sent/s", instanceName);
        AverageTime = counterRegistry.GetAverageValueCounter(_MetricsCategory, "Averate Response Time", instanceName);
    }
}
