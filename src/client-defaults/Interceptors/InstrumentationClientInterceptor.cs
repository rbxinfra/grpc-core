using grpc = Grpc.Core;
using grpc_interceptors = Grpc.Core.Interceptors;

namespace Roblox.Grpc.ClientDefaults.Interceptors;

using System;
using System.Diagnostics;

using Instrumentation;
using ApplicationContext;

using grpc_metrics = Grpc.Common.Metrics;
using Roblox.RequestContext;

/// <summary>
/// Interceptor implementation for Roblox metrics.
/// </summary>
public class InstrumentationClientInterceptor : grpc_interceptors::Interceptor {
  private const string _ApplicationNameHeader = "Roblox-Application-Name";

  private readonly IApplicationContext _ApplicationContext;
  private readonly GrpcClientPerformanceMonitor _PerformanceMonitor;

  /// <summary>
  /// Construct a new instance of <see cref="InstrumentationClientInterceptor"/>
  /// </summary>
  /// <param name="counterRegistry">The <see cref="ICounterRegistry"/></param>
  /// <param name="applicationContext">The <see
  /// cref="IApplicationContext"/></param> <param name="clientName">The name of
  /// the client.</param> <exception cref="ArgumentNullException">
  /// - <paramref name="counterRegistry"/> cannot be null.
  /// - <paramref name="applicationContext"/> cannot be null.
  /// </exception>
  /// <exception cref="ArgumentException"><paramref name="counterRegistry"/>
  /// cannot be null or empty.</exception>
  public InstrumentationClientInterceptor(
      ICounterRegistry counterRegistry, IApplicationContext applicationContext,
      string clientName) {
    if (counterRegistry == null)
      throw new ArgumentNullException(nameof(counterRegistry));
    if (string.IsNullOrEmpty(clientName))
      throw new ArgumentException("Value cannot be null or empty", clientName);

    _ApplicationContext = applicationContext ?? throw new ArgumentNullException(
                                                    nameof(applicationContext));

    _PerformanceMonitor = new(counterRegistry, clientName);
  }

  /// <inheritdoc cref="grpc_interceptors::Interceptor.AsyncUnaryCall{TRequest,
  /// TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest,
  /// TResponse}, AsyncUnaryCallContinuation{TRequest, TResponse})"/>
  public override grpc::AsyncUnaryCall<TResponse>
  AsyncUnaryCall<TRequest, TResponse>(
      TRequest request,
      grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
      AsyncUnaryCallContinuation<TRequest, TResponse> continuation) {
    AddApplicationNameMetadata(ref context);

    _PerformanceMonitor.RequestCounter.Increment();

    var sw = Stopwatch.StartNew();

    var call = continuation(request, context);

    call.ResponseAsync.ContinueWith(t => {
      if (t.Exception == null) {
        _PerformanceMonitor.ResponseCounter.Increment();
        _PerformanceMonitor.AverageTime.Sample(sw.Elapsed.TotalSeconds);

        return;
      }

      _PerformanceMonitor.ResponseCounter.Increment();
    });

    return call;
  }

  /// <inheritdoc
  /// cref="grpc_interceptors::Interceptor.BlockingUnaryCall{TRequest,
  /// TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest,
  /// TResponse}, BlockingUnaryCallContinuation{TRequest, TResponse})"/>
  public override TResponse BlockingUnaryCall<TRequest, TResponse>(
      TRequest request,
      grpc_interceptors.ClientInterceptorContext<TRequest, TResponse> context,
      BlockingUnaryCallContinuation<TRequest, TResponse> continuation) {
    AddApplicationNameMetadata(ref context);

    _PerformanceMonitor.RequestCounter.Increment();

    var sw = Stopwatch.StartNew();

    TResponse result;
    try {
      result = continuation(request, context);
      _PerformanceMonitor.AverageTime.Sample(sw.Elapsed.TotalSeconds);
    } catch {
      _PerformanceMonitor.ResponseCounter.Increment();

      throw;
    }

    return result;
  }

  /// <inheritdoc
  /// cref="grpc_interceptors::Interceptor.AsyncClientStreamingCall{TRequest,
  /// TResponse}(grpc_interceptors.ClientInterceptorContext{TRequest,
  /// TResponse}, AsyncClientStreamingCallContinuation{TRequest, TResponse})"/>
  public override grpc::AsyncClientStreamingCall<TRequest, TResponse>
  AsyncClientStreamingCall<TRequest, TResponse>(
      grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
      AsyncClientStreamingCallContinuation<TRequest, TResponse> continuation) {
    AddApplicationNameMetadata(ref context);

    _PerformanceMonitor.RequestCounter.Increment();

    var sw = Stopwatch.StartNew();

    var continuationCall = continuation(context);
    var call = new grpc::AsyncClientStreamingCall<TRequest, TResponse>(
        new grpc_metrics::WrapperClientStreamWriter<TRequest>(
            continuationCall.RequestStream,
            () => _PerformanceMonitor.StreamSentCounter.Increment()),
        continuationCall.ResponseAsync, continuationCall.ResponseHeadersAsync,
        continuationCall.GetStatus, continuationCall.GetTrailers,
        continuationCall.Dispose);

    call.ResponseAsync.ContinueWith(t => {
      if (t.Exception == null) {
        _PerformanceMonitor.ResponseCounter.Increment();
        _PerformanceMonitor.AverageTime.Sample(sw.Elapsed.TotalSeconds);

        return;
      }

      _PerformanceMonitor.ResponseCounter.Increment();
    });

    return call;
  }

  /// <inheritdoc
  /// cref="grpc_interceptors::Interceptor.AsyncServerStreamingCall{TRequest,
  /// TResponse}(TRequest, grpc_interceptors.ClientInterceptorContext{TRequest,
  /// TResponse}, AsyncServerStreamingCallContinuation{TRequest, TResponse})"/>
  public override grpc::AsyncServerStreamingCall<TResponse>
  AsyncServerStreamingCall<TRequest, TResponse>(
      TRequest request,
      grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
      AsyncServerStreamingCallContinuation<TRequest, TResponse> continuation) {
    AddApplicationNameMetadata(ref context);

    _PerformanceMonitor.RequestCounter.Increment();

    var sw = Stopwatch.StartNew();

    grpc::AsyncServerStreamingCall<TResponse> call;
    try {
      var continuationCall = continuation(request, context);
      call = new grpc::AsyncServerStreamingCall<TResponse>(
          new grpc_metrics::WrapperStreamReader<TResponse>(
              continuationCall.ResponseStream,
              () => _PerformanceMonitor.StreamReceivedCounter.Increment()),
          continuationCall.ResponseHeadersAsync, continuationCall.GetStatus,
          continuationCall.GetTrailers, continuationCall.Dispose);

      _PerformanceMonitor.ResponseCounter.Increment();
      _PerformanceMonitor.AverageTime.Sample(sw.Elapsed.TotalSeconds);
    } catch {
      _PerformanceMonitor.ResponseCounter.Increment();

      throw;
    }

    return call;
  }

  /// <inheritdoc
  /// cref="grpc_interceptors::Interceptor.AsyncDuplexStreamingCall{TRequest,
  /// TResponse}(grpc_interceptors.ClientInterceptorContext{TRequest,
  /// TResponse}, AsyncDuplexStreamingCallContinuation{TRequest, TResponse})"/>
  public override grpc::AsyncDuplexStreamingCall<TRequest, TResponse>
  AsyncDuplexStreamingCall<TRequest, TResponse>(
      grpc_interceptors::ClientInterceptorContext<TRequest, TResponse> context,
      AsyncDuplexStreamingCallContinuation<TRequest, TResponse> continuation) {
    AddApplicationNameMetadata(ref context);

    _PerformanceMonitor.RequestCounter.Increment();

    var sw = Stopwatch.StartNew();

    grpc::AsyncDuplexStreamingCall<TRequest, TResponse> call;
    try {
      var continuationCall = continuation(context);
      var responseStream = new grpc_metrics::WrapperStreamReader<TResponse>(
          continuationCall.ResponseStream,
          () => _PerformanceMonitor.StreamReceivedCounter.Increment());
      call = new grpc::AsyncDuplexStreamingCall<TRequest, TResponse>(
          new grpc_metrics::WrapperClientStreamWriter<TRequest>(
              continuationCall.RequestStream,
              () => _PerformanceMonitor.StreamSentCounter.Increment()),
          responseStream, continuationCall.ResponseHeadersAsync,
          continuationCall.GetStatus, continuationCall.GetTrailers,
          continuationCall.Dispose);

      _PerformanceMonitor.ResponseCounter.Increment();
      _PerformanceMonitor.AverageTime.Sample(sw.Elapsed.TotalSeconds);
    } catch {
      _PerformanceMonitor.ResponseCounter.Increment();

      throw;
    }

    return call;
  }

  private void AddApplicationNameMetadata<TRequest, TResponse>(
      ref grpc_interceptors::ClientInterceptorContext<TRequest, TResponse>
          context)
      where TRequest : class
      where TResponse : class {
    var metadata = context.Options.Headers;
    if (metadata == null) {
      metadata = new grpc::Metadata();
      var options = context.Options.WithHeaders(metadata);
      context =
          new grpc_interceptors::ClientInterceptorContext<TRequest, TResponse>(
              context.Method, context.Host, options);
    }

    metadata.Add(_ApplicationNameHeader, _ApplicationContext.Name);
  }
}
