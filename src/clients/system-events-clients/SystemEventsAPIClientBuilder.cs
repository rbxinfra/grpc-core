using Grpc.Core;
using Grpc.Net.Client;

namespace Roblox.Grpc.Client.SystemEvents;

using System;

using RequestContext;
using Instrumentation;
using ApplicationContext;
using Grpc.ClientDefaults;

using Roblox.Systemevents.Systemevents.V1;

/// <summary>
/// API Client builder for the <see cref="SystemEventsAPI"/>
/// </summary>
public class ApiClientBuilder
{
    private readonly GrpcClientBuilder _ClientBuilder;

    /// <summary>
    /// The base authority value.
    /// </summary>
    public const string BaseAuthorityValue = "roblox.systemevents.systemevents.v1";

    /// <summary>
    /// Gets the <see cref="GrpcClientBuilder"/>
    /// </summary>
    public GrpcClientBuilder ClientBuilder => _ClientBuilder;

    /// <summary>
    /// Construct a new instance of <see cref="ApiClientBuilder"/> with a defualt <see cref="GrpcClientBuilder"/>
    /// </summary>
    /// <param name="apiKey">The api key.</param>
    /// <param name="timeout">The timeout.</param>
    /// <param name="circuitBreakerEnabled">Determines if the circuit breaker is enabled.</param>
    /// <param name="minimumThroughput">The minimum throughput: this many actions or more must pass through the circuit in the timeslice, for statistics to be considered significant and the circuit-breaker to come into action.</param>
    /// <param name="failureThreshold">The failure threshold at which the circuit will break (a number between 0 and 1; eg 0.5 represents breaking if 50% or more of actions result in a handled failure.</param>
    /// <param name="samplingDuration">The duration of the timeslice over which failure ratios are assessed.</param>
    /// <param name="durationOfBreak">The duration the circuit will stay open before resetting.</param>
    public ApiClientBuilder(string apiKey, TimeSpan timeout = default(TimeSpan), bool circuitBreakerEnabled = true, int minimumThroughput = 5, double failureThreshold = 0.25, TimeSpan samplingDuration = default(TimeSpan), TimeSpan durationOfBreak = default(TimeSpan))
    {
        if (string.IsNullOrWhiteSpace(apiKey)) throw new ArgumentException("Should contain no spaces", nameof(apiKey));

        _ClientBuilder = new GrpcClientBuilder(
            StaticCounterRegistry.Instance,
            BaseAuthorityValue,
            apiKey,
            ApplicationContext.Singleton,
            timeout,
            circuitBreakerEnabled,
            minimumThroughput,
            failureThreshold,
            samplingDuration,
            durationOfBreak
        );
    }

    /// <summary>
    /// Construct a new instance of <see cref="ApiClientBuilder"/>
    /// </summary>
    /// <param name="counterRegistry">The <see cref="ICounterRegistry"/></param>
    /// <param name="requestContextLoader">The <see cref="IRequestContextLoader"/></param>
    /// <param name="apiKey">The api key.</param>
    /// <param name="timeout">The timeout.</param>
    /// <param name="circuitBreakerEnabled">Determines if the circuit breaker is enabled.</param>
    /// <param name="minimumThroughput">The minimum throughput: this many actions or more must pass through the circuit in the timeslice, for statistics to be considered significant and the circuit-breaker to come into action.</param>
    /// <param name="failureThreshold">The failure threshold at which the circuit will break (a number between 0 and 1; eg 0.5 represents breaking if 50% or more of actions result in a handled failure.</param>
    /// <param name="samplingDuration">The duration of the timeslice over which failure ratios are assessed.</param>
    /// <param name="durationOfBreak">The duration the circuit will stay open before resetting.</param>
    /// <exception cref="ArgumentNullException">
    /// - <paramref name="counterRegistry"/> cannot be null.
    /// - <paramref name="requestContextLoader"/> cannot be null.
    /// </exception>
    public ApiClientBuilder(ICounterRegistry counterRegistry, IRequestContextLoader requestContextLoader, string apiKey, TimeSpan timeout = default(TimeSpan), bool circuitBreakerEnabled = true, int minimumThroughput = 5, double failureThreshold = 0.25, TimeSpan samplingDuration = default(TimeSpan), TimeSpan durationOfBreak = default(TimeSpan))
    {
        if (string.IsNullOrWhiteSpace(apiKey)) throw new ArgumentException("Should contain no spaces", nameof(apiKey));
        if (counterRegistry == null) throw new ArgumentNullException(nameof(counterRegistry));
        if (requestContextLoader == null) throw new ArgumentNullException(nameof(requestContextLoader));

        _ClientBuilder = new GrpcClientBuilder(
            counterRegistry,
            BaseAuthorityValue,
            apiKey,
            requestContextLoader,
            ApplicationContext.Singleton,
            timeout,
            circuitBreakerEnabled,
            minimumThroughput,
            failureThreshold,
            samplingDuration,
            durationOfBreak
        );
    }

    /// <summary>
    /// Construct a new instance of <see cref="ApiClientBuilder"/>
    /// </summary>
    /// <param name="apiKey">The api key.</param>
    /// <param name="environmentName">The name of the environment, e.g. st1</param>
    /// <param name="timeout">The timeout.</param>
    /// <param name="circuitBreakerEnabled">Determines if the circuit breaker is enabled.</param>
    /// <param name="minimumThroughput">The minimum throughput: this many actions or more must pass through the circuit in the timeslice, for statistics to be considered significant and the circuit-breaker to come into action.</param>
    /// <param name="failureThreshold">The failure threshold at which the circuit will break (a number between 0 and 1; eg 0.5 represents breaking if 50% or more of actions result in a handled failure.</param>
    /// <param name="samplingDuration">The duration of the timeslice over which failure ratios are assessed.</param>
    /// <param name="durationOfBreak">The duration the circuit will stay open before resetting.</param>
    /// <exception cref="ArgumentException"><paramref name="environmentName"/> should contain no spaces</exception>
    public ApiClientBuilder(string apiKey, string environmentName, TimeSpan timeout = default(TimeSpan), bool circuitBreakerEnabled = true, int minimumThroughput = 5, double failureThreshold = 0.25, TimeSpan samplingDuration = default(TimeSpan), TimeSpan durationOfBreak = default(TimeSpan))
    {
        if (string.IsNullOrWhiteSpace(apiKey)) throw new ArgumentException("Should contain no spaces", nameof(apiKey));
        if (string.IsNullOrWhiteSpace(environmentName)) throw new ArgumentException("Should contain no spaces", nameof(environmentName));

        _ClientBuilder = new GrpcClientBuilder(
            StaticCounterRegistry.Instance,
            $"{BaseAuthorityValue}-{environmentName}",
            apiKey,
            ApplicationContext.Singleton,
            timeout,
            circuitBreakerEnabled,
            minimumThroughput,
            failureThreshold,
            samplingDuration,
            durationOfBreak
        );
    }

    /// <summary>
    /// Construct a new instance of <see cref="ApiClientBuilder"/>
    /// </summary>
    /// <param name="counterRegistry">The <see cref="ICounterRegistry"/></param>
    /// <param name="apiKey">The api key.</param>
    /// <param name="environmentName">The name of the environment, e.g. st1</param>
    /// <param name="requestContextLoader">The <see cref="IRequestContextLoader"/></param>
    /// <param name="timeout">The timeout.</param>
    /// <param name="circuitBreakerEnabled">Determines if the circuit breaker is enabled.</param>
    /// <param name="minimumThroughput">The minimum throughput: this many actions or more must pass through the circuit in the timeslice, for statistics to be considered significant and the circuit-breaker to come into action.</param>
    /// <param name="failureThreshold">The failure threshold at which the circuit will break (a number between 0 and 1; eg 0.5 represents breaking if 50% or more of actions result in a handled failure.</param>
    /// <param name="samplingDuration">The duration of the timeslice over which failure ratios are assessed.</param>
    /// <param name="durationOfBreak">The duration the circuit will stay open before resetting.</param>
    /// <exception cref="ArgumentException"><paramref name="environmentName"/> should contain no spaces</exception>
    /// <exception cref="ArgumentNullException">
    /// - <paramref name="counterRegistry"/> cannot be null.
    /// - <paramref name="requestContextLoader"/> cannot be null.
    /// </exception>
    public ApiClientBuilder(ICounterRegistry counterRegistry, IRequestContextLoader requestContextLoader, string apiKey, string environmentName, TimeSpan timeout = default(TimeSpan), bool circuitBreakerEnabled = true, int minimumThroughput = 5, double failureThreshold = 0.25, TimeSpan samplingDuration = default(TimeSpan), TimeSpan durationOfBreak = default(TimeSpan))
    {
        if (string.IsNullOrWhiteSpace(apiKey)) throw new ArgumentException("Should contain no spaces", nameof(apiKey));
        if (string.IsNullOrWhiteSpace(environmentName)) throw new ArgumentException("Should contain no spaces", nameof(environmentName));
        if (counterRegistry == null) throw new ArgumentNullException(nameof(counterRegistry));
        if (requestContextLoader == null) throw new ArgumentNullException(nameof(requestContextLoader));

        _ClientBuilder = new GrpcClientBuilder(
            counterRegistry,
            $"{BaseAuthorityValue}-{environmentName}", apiKey,
            requestContextLoader,
            ApplicationContext.Singleton,
            timeout,
            circuitBreakerEnabled,
            minimumThroughput,
            failureThreshold,
            samplingDuration,
            durationOfBreak
        );
    }

    /// <summary>
    /// Build an <see cref="SystemEventsAPI.SystemEventsAPIClient"/> with an address.
    /// </summary>
    /// <param name="address">The address.</param>
    /// <returns>The <see cref="SystemEventsAPI.SystemEventsAPIClient"/>.</returns>
    public SystemEventsAPI.SystemEventsAPIClient BuildApiClient(string address)
        => InstantiateApiClient(_ClientBuilder.BuildCallInvoker(address));

    /// <summary>
    /// Build an <see cref="SystemEventsAPI.SystemEventsAPIClient"/> with an address and options.
    /// </summary>
    /// <param name="address">The address.</param>
    /// <param name="options">The <see cref="GrpcChannelOptions"/>.</param>
    /// <returns>The <see cref="SystemEventsAPI.SystemEventsAPIClient"/>.</returns>
    public SystemEventsAPI.SystemEventsAPIClient BuildApiClient(string address, GrpcChannelOptions options)
        => InstantiateApiClient(_ClientBuilder.BuildCallInvoker(address, options));

    /// <summary>
    /// Build an <see cref="SystemEventsAPI.SystemEventsAPIClient"/> with an address.
    /// </summary>
    /// <param name="address">The address.</param>
    /// <returns>The <see cref="SystemEventsAPI.SystemEventsAPIClient"/>.</returns>
    public SystemEventsAPI.SystemEventsAPIClient BuildApiClient(Uri address)
        => InstantiateApiClient(_ClientBuilder.BuildCallInvoker(address));

    /// <summary>
    /// Build an <see cref="SystemEventsAPI.SystemEventsAPIClient"/> with an address and options.
    /// </summary>
    /// <param name="address">The address.</param>
    /// <param name="options">The <see cref="GrpcChannelOptions"/>.</param>
    /// <returns>The <see cref="SystemEventsAPI.SystemEventsAPIClient"/>.</returns>
    public SystemEventsAPI.SystemEventsAPIClient BuildApiClient(Uri address, GrpcChannelOptions options)
        => InstantiateApiClient(_ClientBuilder.BuildCallInvoker(address, options));

    /// <summary>
    /// Instantiate an <see cref="SystemEventsAPI.SystemEventsAPIClient"/> with a <see cref="CallInvoker"/>
    /// </summary>
    /// <param name="callInvoker">The <see cref="CallInvoker"/>.</param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"><paramref name="callInvoker"/> cannot be null.</exception>
    public static SystemEventsAPI.SystemEventsAPIClient InstantiateApiClient(CallInvoker callInvoker)
    {
        if (callInvoker == null) throw new ArgumentNullException(nameof(callInvoker));

        return new SystemEventsAPI.SystemEventsAPIClient(callInvoker);
    }
}
