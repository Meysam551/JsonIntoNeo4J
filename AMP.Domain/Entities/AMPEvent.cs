
namespace AMP.Domain.Entities;

public class AMPEvent
{
    public string ClientId { get; private set; }
    public string Event { get; private set; }
    public string Trigger { get; private set; }
    public string FromChainId { get; private set; }
    public string ToChainId { get; private set; }

    public AMPEvent(string clientId, string @event, string trigger, string fromChainId, string toChainId)
    {
        ClientId = clientId;
        Event = @event;
        Trigger = trigger;
        FromChainId = fromChainId;
        ToChainId = toChainId;
    }
}
