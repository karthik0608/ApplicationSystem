namespace Application.PluginServer.Shared;

public interface IPluginService
{
    string Name { get; }

    // Accepts input data and returns result data
    // Host will forward Token here; plugin is responsible for validating it
    Task<ExecuteResponse> Execute(ExecuteRequest request);
}