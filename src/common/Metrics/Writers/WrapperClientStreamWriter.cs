using grpc = Grpc.Core;

namespace Roblox.Grpc.Common.Metrics;

using System;
using System.Threading.Tasks;

/// <summary>
/// Wrapper for <see cref="grpc::IClientStreamWriter{T}"/>
/// </summary>
/// <typeparam name="T">The type of the current.</typeparam>
public class WrapperClientStreamWriter<T> : grpc::IClientStreamWriter<T>
{
    private readonly grpc::IClientStreamWriter<T> _writer;
    private readonly Action _onMessage;

    /// <summary>
    /// Construct a new instance of <see cref="WrapperClientStreamWriter{T}"/>
    /// </summary>
    /// <param name="writer">The <see cref="grpc::IClientStreamWriter{T}"/></param>
    /// <param name="onMessage">The action to invoke on message.</param>
    public WrapperClientStreamWriter(grpc::IClientStreamWriter<T> writer, Action onMessage)
    {
        _writer = writer;
        _onMessage = onMessage;
    }

    /// <inheritdoc cref="grpc::IAsyncStreamWriter{T}.WriteOptions"/>
    public grpc::WriteOptions WriteOptions
    {
        get => _writer.WriteOptions;
        set => _writer.WriteOptions = value;
    }

    /// <inheritdoc cref="grpc::IAsyncStreamWriter{T}.WriteAsync(T)"/>
    public Task WriteAsync(T message)
    {
        return _writer
            .WriteAsync(message)
            .ContinueWith(t => _onMessage());
    }

    /// <inheritdoc cref="grpc::IClientStreamWriter{T}.CompleteAsync"/>
    public Task CompleteAsync() => _writer.CompleteAsync();
}
