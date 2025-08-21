using Application.PluginServer.Shared;
using ProtoBuf.Grpc;

namespace Application.PluginServer.Services;

public class PluginExecutorService(IPluginExecutor executor) : IPluginExecutor
{
    private readonly PluginExecutor _executor = (PluginExecutor)executor;

    public Task<ExecuteResponse> ExecuteService(ExecuteRequest request, CallContext context = default)
    {
        return _executor.ExecuteService(request, context);
    }
}