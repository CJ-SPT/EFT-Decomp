using System.Reflection;

namespace EFT.GlobalEvents;

[Obfuscation(Exclude = true)]
public abstract class SyncEventFromServer : SyncEvent, ISyncFromServerEvent, ISyncEvent, IEvent
{
    protected SyncEventFromServer() { }
}
