using System.ServiceModel;
using ProtoBuf.Grpc;

namespace Application.PluginServer.Shared;

[ServiceContract]
public interface IPluginExecutor
{
    [OperationContract]
    Task<ExecuteResponse> ExecuteService(ExecuteRequest request, CallContext context = default);
}