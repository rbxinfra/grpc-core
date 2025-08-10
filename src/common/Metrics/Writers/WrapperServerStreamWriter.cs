using grpc = Grpc.Core;

namespace Roblox.Grpc.Common.Metrics;

using System;
using System.Threading.Tasks;

/// <summary>
/// Wrapper for <see cref="grpc::IServerStreamWriter{T}"/>.
/// </summary>
/// <typeparam name="T">The type of the current.</typeparam>
public class WrapperServerStreamWriter<T> : grpc::IServerStreamWriter<T>
{
    private readonly grpc::IServerStreamWriter<T> _writer;
    private readonly Action _onMessage;

    /// <summary>
    /// Construct a new instance of <see cref="WrapperClientStreamWriter{T}"/>
    /// </summary>
    /// <param name="writer">The <see cref="grpc::IServerStreamWriter{T}"/></param>
    /// <param name="onMessage">The action to invoke on message.</param>
    public WrapperServerStreamWriter(grpc::IServerStreamWriter<T> writer, Action onMessage)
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
}
