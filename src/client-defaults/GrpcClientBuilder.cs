using grpc = Grpc.Core;
using grpc_client = Grpc.Net.Client;
using grpc_interceptors = Grpc.Core.Interceptors;

namespace Roblox.Grpc.ClientDefaults;

using System;
using System.Linq;
using System.Collections.Generic;

using RequestContext;
using Instrumentation;
using ApplicationContext;

using grpc_interceptors;
using grpc_prometheus_interceptors = GrpcPrometheus;
using grpc_common_interceptors = Roblox.Grpc.Common.Interceptors;
using grpc_defaults_interceptors = Roblox.Grpc.ClientDefaults.Interceptors;
using grpc_apicontrolplane_interceptors = Roblox.Grpc.Client.ApiControlPlane;

/// <summary>
/// Builder for Roblox gRPC clients.
/// </summary>
public sealed class GrpcClientBuilder
{
    private readonly List<grpc_interceptors::Interceptor> _Interceptors;

    /// <summary>
    /// Gets the <see cref="grpc_interceptors::Interceptor"/>s
    /// </summary>
    public List<grpc_interceptors::Interceptor> Interceptors => _Interceptors;

    /// <summary>
    /// Construct a new instance of <see cref="GrpcClientBuilder"/>
    /// </summary>
    /// <param name="counterRegistry">The <see cref="ICounterRegistry"/></param>
    /// <param name="authority">The authority, e.g. roblox.runtimeconfiguration.orbiter.v1</param>
    /// <param name="applicationContext">The <see cref="IApplicationContext"/>.</param>
    /// <param name="timeout">The timeout.</param>
    /// <param name="circuitBreakerEnabled">Determines if the circuit breaker is enabled.</param>
    /// <param name="minimumThroughput">The minimum throughput: this many actions or more must pass through the circuit in the timeslice, for statistics to be considered significant and the circuit-breaker to come into action.</param>
    /// <param name="failureThreshold">The failure threshold at which the circuit will break (a number between 0 and 1; eg 0.5 represents breaking if 50% or more of actions result in a handled failure.</param>
    /// <param name="samplingDuration">The duration of the timeslice over which failure ratios are assessed.</param>
    /// <param name="durationOfBreak">The duration the circuit will stay open before resetting.</param>
    /// <exception cref="ArgumentNullException"><paramref name="counterRegistry"/> cannot be null.</exception>
    /// <exception cref="ArgumentException">Provide the value of the authority metadata header</exception>
    public GrpcClientBuilder(
        ICounterRegistry counterRegistry, 
        string authority, 
        IApplicationContext applicationContext = null, 
        TimeSpan timeout = default, 
        bool circuitBreakerEnabled = true, 
        int minimumThroughput = 5, 
        double failureThreshold = 0.25, 
        TimeSpan samplingDuration = default, 
        TimeSpan durationOfBreak = default
    )
    {
        if (counterRegistry == null) throw new ArgumentNullException(nameof(counterRegistry));
        if (string.IsNullOrWhiteSpace(authority)) 
            throw new ArgumentException("Provide the value of the authority metadata header", nameof(authority));

        applicationContext ??= ApplicationContext.Singleton;

        if (timeout == default) timeout = TimeSpan.FromSeconds(5);
        if (samplingDuration == default) timeout = TimeSpan.FromSeconds(5);
        if (durationOfBreak == default) timeout = TimeSpan.FromSeconds(10);

        _Interceptors = new List<grpc_interceptors::Interceptor>()
        {
            new grpc_common_interceptors::PreflightInterceptor(authority),
            new grpc_prometheus_interceptors::ClientInterceptor(true),
            new grpc_defaults_interceptors::InstrumentationClientInterceptor(counterRegistry, applicationContext, authority)
        };

        if (circuitBreakerEnabled)
            _Interceptors.Add(new grpc_common_interceptors::CircuitBreakerPolicyInterceptor(minimumThroughput, failureThreshold, samplingDuration, durationOfBreak));

        _Interceptors.Add(new grpc_common_interceptors.TimeoutInterceptor(timeout));
    }

    /// <summary>
    /// Construct a new instance of <see cref="GrpcClientBuilder"/>
    /// </summary>
    /// <param name="counterRegistry">The <see cref="ICounterRegistry"/></param>
    /// <param name="authority">The authority, e.g. roblox.runtimeconfiguration.orbiter.v1</param>
    /// <param name="apiKey">The API key.</param>
    /// <param name="applicationContext">The <see cref="IApplicationContext"/>.</param>
    /// <param name="timeout">The timeout.</param>
    /// <param name="circuitBreakerEnabled">Determines if the circuit breaker is enabled.</param>
    /// <param name="minimumThroughput">The minimum throughput: this many actions or more must pass through the circuit in the timeslice, for statistics to be considered significant and the circuit-breaker to come into action.</param>
    /// <param name="failureThreshold">The failure threshold at which the circuit will break (a number between 0 and 1; eg 0.5 represents breaking if 50% or more of actions result in a handled failure.</param>
    /// <param name="samplingDuration">The duration of the timeslice over which failure ratios are assessed.</param>
    /// <param name="durationOfBreak">The duration the circuit will stay open before resetting.</param>
    /// <exception cref="ArgumentNullException"><paramref name="counterRegistry"/> cannot be null.</exception>
    /// <exception cref="ArgumentException">
    /// - Provide the value of the authority metadata header
    /// - Provide the value of the apiKey metadata header
    /// </exception>
    public GrpcClientBuilder(
        ICounterRegistry counterRegistry, 
        string authority, 
        string apiKey, 
        IApplicationContext applicationContext = null, 
        TimeSpan timeout = default, 
        bool circuitBreakerEnabled = true, 
        int minimumThroughput = 5, 
        double failureThreshold = 0.25, 
        TimeSpan samplingDuration = default, 
        TimeSpan durationOfBreak = default
    )
    {
        if (counterRegistry == null) throw new ArgumentNullException(nameof(counterRegistry));
        if (string.IsNullOrWhiteSpace(authority))
            throw new ArgumentException("Provide the value of the authority metadata header", nameof(authority));
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new ArgumentException("Provide the value of the apiKey metadata header", nameof(apiKey));

        applicationContext ??= ApplicationContext.Singleton;

        if (timeout == default) timeout = TimeSpan.FromSeconds(5);
        if (samplingDuration == default) timeout = TimeSpan.FromSeconds(5);
        if (durationOfBreak == default) timeout = TimeSpan.FromSeconds(10);

        _Interceptors = new List<grpc_interceptors::Interceptor>()
        {
            new grpc_common_interceptors::PreflightInterceptor(authority),
            new grpc_prometheus_interceptors::ClientInterceptor(true),
            new grpc_apicontrolplane_interceptors::ApiKeyInterceptor(apiKey),
            new grpc_defaults_interceptors::InstrumentationClientInterceptor(counterRegistry, applicationContext, authority)
        };

        if (circuitBreakerEnabled)
            _Interceptors.Add(new grpc_common_interceptors::CircuitBreakerPolicyInterceptor(minimumThroughput, failureThreshold, samplingDuration, durationOfBreak));

        _Interceptors.Add(new grpc_common_interceptors.TimeoutInterceptor(timeout));
    }

    /// <summary>
    /// Construct a new instance of <see cref="GrpcClientBuilder"/>
    /// </summary>
    /// <param name="counterRegistry">The <see cref="ICounterRegistry"/></param>
    /// <param name="authority">The authority, e.g. roblox.runtimeconfiguration.orbiter.v1</param>
    /// <param name="requestContextLoader">The <see cref="IRequestContextLoader"/>.</param>
    /// <param name="applicationContext">The <see cref="IApplicationContext"/>.</param>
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
    /// <exception cref="ArgumentException">Provide the value of the authority metadata header</exception>
    public GrpcClientBuilder(
        ICounterRegistry counterRegistry, 
        string authority, 
        IRequestContextLoader requestContextLoader, 
        IApplicationContext applicationContext = null, 
        TimeSpan timeout = default, 
        bool circuitBreakerEnabled = true, 
        int minimumThroughput = 5, 
        double failureThreshold = 0.25, 
        TimeSpan samplingDuration = default, 
        TimeSpan durationOfBreak = default
    )
    {
        if (counterRegistry == null) throw new ArgumentNullException(nameof(counterRegistry));
        if (requestContextLoader == null) throw new ArgumentNullException(nameof(requestContextLoader));
        if (string.IsNullOrWhiteSpace(authority))
            throw new ArgumentException("Provide the value of the authority metadata header", nameof(authority));

        applicationContext ??= ApplicationContext.Singleton;

        if (timeout == default) timeout = TimeSpan.FromSeconds(5);
        if (samplingDuration == default) timeout = TimeSpan.FromSeconds(5);
        if (durationOfBreak == default) timeout = TimeSpan.FromSeconds(10);

        _Interceptors = new List<grpc_interceptors::Interceptor>()
        {
            new grpc_common_interceptors::PreflightInterceptor(authority),
            new grpc_prometheus_interceptors::ClientInterceptor(true),
            new grpc_defaults_interceptors::RequestContextInterceptor(requestContextLoader),
            new grpc_defaults_interceptors::InstrumentationClientInterceptor(counterRegistry, applicationContext, authority)
        };

        if (circuitBreakerEnabled)
            _Interceptors.Add(new grpc_common_interceptors::CircuitBreakerPolicyInterceptor(minimumThroughput, failureThreshold, samplingDuration, durationOfBreak));

        _Interceptors.Add(new grpc_common_interceptors.TimeoutInterceptor(timeout));
    }

    /// <summary>
    /// Construct a new instance of <see cref="GrpcClientBuilder"/>
    /// </summary>
    /// <param name="counterRegistry">The <see cref="ICounterRegistry"/></param>
    /// <param name="authority">The authority, e.g. roblox.runtimeconfiguration.orbiter.v1</param>
    /// <param name="apiKey">The API key.</param>
    /// <param name="requestContextLoader">The <see cref="IRequestContextLoader"/>.</param>
    /// <param name="applicationContext">The <see cref="IApplicationContext"/>.</param>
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
    /// <exception cref="ArgumentException">
    /// - Provide the value of the authority metadata header
    /// - Provide the value of the apiKey metadata header
    /// </exception>
    public GrpcClientBuilder(
        ICounterRegistry counterRegistry, 
        string authority, 
        string apiKey, 
        IRequestContextLoader requestContextLoader, 
        IApplicationContext applicationContext = null, 
        TimeSpan timeout = default, 
        bool circuitBreakerEnabled = true, 
        int minimumThroughput = 5, 
        double failureThreshold = 0.25, 
        TimeSpan samplingDuration = default, 
        TimeSpan durationOfBreak = default
    )
    {
        if (counterRegistry == null) throw new ArgumentNullException(nameof(counterRegistry));
        if (requestContextLoader == null) throw new ArgumentNullException(nameof(requestContextLoader));
        if (string.IsNullOrWhiteSpace(authority))
            throw new ArgumentException("Provide the value of the authority metadata header", nameof(authority));
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new ArgumentException("Provide the value of the apiKey metadata header", nameof(apiKey));

        applicationContext ??= ApplicationContext.Singleton;

        if (timeout == default) timeout = TimeSpan.FromSeconds(5);
        if (samplingDuration == default) timeout = TimeSpan.FromSeconds(5);
        if (durationOfBreak == default) timeout = TimeSpan.FromSeconds(10);

        _Interceptors = new List<grpc_interceptors::Interceptor>()
        {
            new grpc_common_interceptors::PreflightInterceptor(authority),
            new grpc_prometheus_interceptors::ClientInterceptor(true),
            new grpc_defaults_interceptors::RequestContextInterceptor(requestContextLoader),
            new grpc_apicontrolplane_interceptors::ApiKeyInterceptor(apiKey),
            new grpc_defaults_interceptors::InstrumentationClientInterceptor(counterRegistry, applicationContext, authority)
        };

        if (circuitBreakerEnabled)
            _Interceptors.Add(new grpc_common_interceptors::CircuitBreakerPolicyInterceptor(minimumThroughput, failureThreshold, samplingDuration, durationOfBreak));

        _Interceptors.Add(new grpc_common_interceptors.TimeoutInterceptor(timeout));
    }

    /// <summary>
    /// Build the call invoker with address.
    /// </summary>
    /// <param name="address">The address.</param>
    /// <returns>The <see cref="grpc::CallInvoker"/></returns>
    public grpc::CallInvoker BuildCallInvoker(string address)
        => AttachDefaultInterceptors(grpc_client::GrpcChannel.ForAddress(address));

    /// <summary>
    /// Build the call invoker with address and options.
    /// </summary>
    /// <param name="address">The address.</param>
    /// <param name="options">The <see cref="grpc_client::GrpcChannelOptions"/></param>
    /// <returns>The <see cref="grpc::CallInvoker"/></returns>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> cannot be null.</exception>
    public grpc::CallInvoker BuildCallInvoker(string address, grpc_client::GrpcChannelOptions options)
    {
        if (options == null) throw new ArgumentNullException(nameof(options));

        return AttachDefaultInterceptors(grpc_client::GrpcChannel.ForAddress(address, options));
    }

    /// <summary>
    /// Build the call invoker with address.
    /// </summary>
    /// <param name="address">The address.</param>
    /// <returns>The <see cref="grpc::CallInvoker"/></returns>
    public grpc::CallInvoker BuildCallInvoker(Uri address) 
        => AttachDefaultInterceptors(grpc_client::GrpcChannel.ForAddress(address));

    /// <summary>
    /// Build the call invoker with address and options.
    /// </summary>
    /// <param name="address">The address.</param>
    /// <param name="options">The <see cref="grpc_client::GrpcChannelOptions"/></param>
    /// <returns>The <see cref="grpc::CallInvoker"/></returns>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> cannot be null.</exception>
    public grpc::CallInvoker BuildCallInvoker(Uri address, grpc_client::GrpcChannelOptions options)
    {
        if (options == null) throw new ArgumentNullException(nameof(options));

        return AttachDefaultInterceptors(grpc_client::GrpcChannel.ForAddress(address, options));
    }

    /// <summary>
    /// Attach the default <see cref="grpc_interceptors::Interceptor"/>s to the chanel.
    /// </summary>
    /// <param name="channel">The see <see cref="grpc_client::GrpcChannel"/></param>
    /// <returns>The <see cref="grpc::CallInvoker"/></returns>
    /// <exception cref="ArgumentNullException"><paramref name="channel"/> cannot be null.</exception>
    public grpc::CallInvoker AttachDefaultInterceptors(grpc_client::GrpcChannel channel)
    {
        if (channel == null) throw new ArgumentNullException(nameof(channel));

        return channel.Intercept(_Interceptors.ToArray());
    }
}
