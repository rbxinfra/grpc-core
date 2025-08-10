using grpc = Grpc.Core;

namespace Roblox.Grpc.Common.Metrics;

using System;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Wrapper for <see cref="grpc::IAsyncStreamReader{T}"/>
/// </summary>
/// <typeparam name="T">The type of the current.</typeparam>
public class WrapperStreamReader<T> : grpc::IAsyncStreamReader<T>
{
    private readonly grpc::IAsyncStreamReader<T> _reader;
    private readonly Action _onMessage;

    /// <inheritdoc cref="grpc::IAsyncStreamReader{T}.Current"/>
    public T Current => _reader.Current;

    /// <summary>
    /// Construct a new instance of <see cref="WrapperStreamReader{T}"/>
    /// </summary>
    /// <param name="reader">The <see cref="grpc::IAsyncStreamReader{T}"/></param>
    /// <param name="onMessage">The action to invoke on message.</param>
    public WrapperStreamReader(grpc::IAsyncStreamReader<T> reader, Action onMessage)
    {
        _reader = reader;
        _onMessage = onMessage;
    }

    /// <inheritdoc cref="grpc::IAsyncStreamReader{T}.MoveNext(CancellationToken)"/>
    public Task<bool> MoveNext(CancellationToken cancellationToken)
    {
        var readerTask = _reader.MoveNext(cancellationToken);

        readerTask.ContinueWith(t => _onMessage(), cancellationToken);

        return readerTask;
    }
}
