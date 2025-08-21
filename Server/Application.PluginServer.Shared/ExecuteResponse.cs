using ProtoBuf;

namespace Application.PluginServer.Shared;

[ProtoContract]
public class ExecuteResponse
{
    [ProtoMember(1)]
    public string Id {get; set;} = string.Empty;
    
    [ProtoMember(2)]
    public bool IsSuccess {get; set;} = false;
    
    [ProtoMember(3)]
    public string Data {get; set;} = string.Empty;
    
    [ProtoMember(4)]
    public string ErrorMessage {get; set;} = string.Empty;
    
    [ProtoMember(5)]
    public string Timestamp {get; set;} = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
}