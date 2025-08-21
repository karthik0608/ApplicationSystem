using ProtoBuf;

namespace Application.PluginServer.Shared;

[ProtoContract]
public class ExecuteRequest
{
    [ProtoMember(1)]
    public string Id {get; set;} = string.Empty;
    
    [ProtoMember(2)]
    public string ServiceName  {get; set;} = string.Empty;
    
    [ProtoMember(3)]
    public string Operation { get; set; } = string.Empty; // ✅ NEW
    
    [ProtoMember(4)]
    public string Data { get; set; } = string.Empty;
    
    [ProtoMember(5)]
    public string UserContext { get; set; } = string.Empty;
}