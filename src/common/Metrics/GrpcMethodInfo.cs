using grpc = Grpc.Core;

namespace Roblox.Grpc.Common.Metrics;

using System;

/// <summary>
/// gRPC method information.
/// </summary>
public class GrpcMethodInfo
{
    private readonly grpc::MethodType _type;

    /// <summary>
    /// The name of the gRPC service.
    /// </summary>
    public string ServiceName { get; }

    /// <summary>
    /// The name of the gRPC method.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// The type of the gRPC method.
    /// </summary>
    public string MethodType
        => _type switch
        {
            grpc::MethodType.Unary => "unary",
            grpc::MethodType.ClientStreaming => "client_stream",
            grpc::MethodType.ServerStreaming => "server_stream",
            grpc::MethodType.DuplexStreaming => "bidi_stream",
            _ => "unary",
        };

    /// <summary>
    /// Construct a new instance of <see cref="GrpcMethodInfo"/>
    /// </summary>
    /// <param name="fullName">The fulle name.</param>
    /// <param name="type">The <see cref="grpc::MethodType"/></param>
    public GrpcMethodInfo(string fullName, grpc::MethodType type)
    {
        var methodInfo = fullName.Split(new[] { '/' }, StringSplitOptions.None);

        _type = type;

        ServiceName = methodInfo[1];
        Name = methodInfo[2];
    }
}
