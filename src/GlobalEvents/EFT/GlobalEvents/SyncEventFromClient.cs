using System.Reflection;

namespace EFT.GlobalEvents;

[Obfuscation(Exclude = true)]
public abstract class SyncEventFromClient : SyncEvent, ISyncFromClientEvent, ISyncEvent, IEvent
{
    public int OriginPlayerRaidId { get; set; }

    protected SyncEventFromClient() { }
}
